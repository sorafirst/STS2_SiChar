using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 泼墨成雨：2 费 / 稀有 / 技能 / 消耗。
/// 写意 30（升级 40）。
/// </summary>
public sealed class SiInkDownpour : SiCardModel
{
    private const int WriteIntentAmount = 30;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", WriteIntentAmount),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    public SiInkDownpour() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await SiWriteIntent.Add(choiceContext, Owner, DynamicVars["Stacks"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Stacks"].UpgradeValueBy(10m);   // 30 → 40
}
