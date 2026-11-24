using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Cards;

/// <summary>
/// 重绘：0 费 / 普通 / 技能 / 自身。
/// 把抽牌堆里的一张化物牌变化为任意一种化物牌。
/// 化物改版后化物牌是 4 张衍生牌（行度/存禄/解燥/用奇），所以这里是「先选抽牌堆里的那张，再选变成哪种」。
/// </summary>
public sealed class SiRedraw : SiCardModel
{
    public SiRedraw() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }

    /// <summary>抽牌堆里没有化物牌时不可打出（卡面变灰）。</summary>
    protected override bool IsPlayable => Owner == null || HasCreaInDraw(Owner);

    private static bool HasCreaInDraw(MegaCrit.Sts2.Core.Entities.Players.Player owner)
    {
        try
        {
            return owner.Creature.CombatState != null
                && PileType.Draw.GetPile(owner).Cards.Any(IsCrea);
        }
        catch
        {
            return false;
        }
    }

    internal static bool IsCrea(CardModel? card)
    {
        return card is SiCadence or SiFortune or SiQuench or SiStratagem;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> picked = (await CardSelectCmd.FromCombatPile(
            choiceContext,
            PileType.Draw.GetPile(Owner),
            Owner,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
            IsCrea)).ToList();

        CardModel? original = picked.FirstOrDefault();
        if (original == null)
        {
            return;
        }

        // FromChooseACardScreen 只支持 <= 3 张，这里有 4 种化物，用网格选择。
        CardModel? target = (await CardSelectCmd.FromSimpleGrid(
            choiceContext,
            CreaCandidates(Owner),
            Owner,
            new CardSelectorPrefs(new LocString("cards", "SICHAR-SI_CREA_TRANSFORM_PROMPT"), 1)))
            .FirstOrDefault();

        if (target == null)
        {
            return;
        }

        if (target is SiCadence) await CardCmd.TransformTo<SiCadence>(original);
        else if (target is SiFortune) await CardCmd.TransformTo<SiFortune>(original);
        else if (target is SiQuench) await CardCmd.TransformTo<SiQuench>(original);
        else if (target is SiStratagem) await CardCmd.TransformTo<SiStratagem>(original);
    }

    /// <summary>4 种化物的候选（每场战斗里临时创建，只用于选牌界面）。</summary>
    internal static IReadOnlyList<CardModel> CreaCandidates(MegaCrit.Sts2.Core.Entities.Players.Player owner)
    {
        MegaCrit.Sts2.Core.Combat.ICombatState combat = owner.Creature.CombatState!;
        return new List<CardModel>
        {
            combat.CreateCard<SiCadence>(owner),
            combat.CreateCard<SiFortune>(owner),
            combat.CreateCard<SiQuench>(owner),
            combat.CreateCard<SiStratagem>(owner),
        };
    }
}
