using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 机灵的伙计：1 费 / 罕见 / 技能。
/// 将抽牌堆的 1（升级 2）张牌变化为任意化物牌。
/// </summary>
public sealed class SiCleverFellow : SiCardModel
{
    public SiCleverFellow() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(1),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    protected override bool IsPlayable => Owner == null || PileType.Draw.GetPile(Owner).Cards.Count > 0;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int count = Math.Min(DynamicVars.Cards.IntValue, PileType.Draw.GetPile(Owner).Cards.Count);
        if (count <= 0)
        {
            return;
        }

        List<CardModel> picked = (await CardSelectCmd.FromCombatPile(
            choiceContext,
            PileType.Draw.GetPile(Owner),
            Owner,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, count))).ToList();

        foreach (CardModel original in picked)
        {
            CardModel? target = (await CardSelectCmd.FromSimpleGrid(
                choiceContext,
                SiCreaUtil.Candidates(Owner),
                Owner,
                new CardSelectorPrefs(new LocString("cards", "SICHAR-SI_CREA_TRANSFORM_PROMPT"), 1))).FirstOrDefault();

            if (target is SiFortune) await CardCmd.TransformTo<SiFortune>(original);
            else if (target is SiStratagem) await CardCmd.TransformTo<SiStratagem>(original);
            else if (target is SiCadence) await CardCmd.TransformTo<SiCadence>(original);
            else if (target is SiQuench) await CardCmd.TransformTo<SiQuench>(original);
            else await SiCreaUtil.TransformToRandomCrea(Owner, original);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);   // 1 → 2 张
}
