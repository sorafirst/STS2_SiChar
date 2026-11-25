using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Cards;

/// <summary>
/// 重绘：1 费（升级 0 费）/ 普通 / 技能 / 自身。
/// 把**手牌中**的一张化物牌变化为任意一种化物牌。
/// </summary>
public sealed class SiRedraw : SiCardModel
{
    public SiRedraw() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 3m),
    };

    protected override bool IsPlayable => Owner == null || HandCrea(Owner) != null;

    private static CardModel? HandCrea(MegaCrit.Sts2.Core.Entities.Players.Player owner)
    {
        try
        {
            return PileType.Hand.GetPile(owner).Cards.FirstOrDefault(SiCreaUtil.IsCrea);
        }
        catch
        {
            return null;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> picked = (await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1),
            SiCreaUtil.IsCrea,
            this)).ToList();

        CardModel? original = picked.FirstOrDefault();
        if (original == null)
        {
            return;
        }

        CardModel? target = (await CardSelectCmd.FromSimpleGrid(
            choiceContext,
            SiCreaUtil.Candidates(Owner),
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

        await SiWriteIntent.Add(choiceContext, Owner, DynamicVars["Stacks"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Stacks"].UpgradeValueBy(2m);   // 3 → 5
}
