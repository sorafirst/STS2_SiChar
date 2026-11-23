#nullable enable
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 研磨：1 费 / 罕见 / 能力 / 自身。
/// 墨痕的附加伤害增加 4 点（从 4 变 8）。
/// 数值由 SiInkMarkPower 在算加成时读取，所以它同时放大回锋的第二次触发与绝笔的计数前伤害。
/// </summary>
public sealed class SiGrind : SiCardModel
{
    public SiGrind() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DynamicVar("Bonus", 4m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiGrindPower>(
            choiceContext, Owner.Creature, DynamicVars["Bonus"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["Bonus"].UpgradeValueBy(2m);
}
