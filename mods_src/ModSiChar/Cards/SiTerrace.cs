using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 地垒：3 费 / 罕见 / 能力 / 自身。
/// 回合开始时格挡不清空，但最多保留 8（12）点。
/// 这是防御端的结构性件：叠再高的格挡也只会留下上限那么多，
/// 所以它买的不是「无上限盾墙」，而是「每回合开局都有 8 点缓冲」。
/// 上限随升级走能力层数，改数值只需要改卡面 IntVar。
/// </summary>
public sealed class SiTerrace : SiCardModel
{
    public SiTerrace() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Cap", 8m),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiTerracePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Cap"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade() => DynamicVars["Cap"].UpgradeValueBy(4m);
}
