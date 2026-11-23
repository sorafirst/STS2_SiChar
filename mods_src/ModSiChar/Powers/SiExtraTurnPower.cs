#nullable enable
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace SiChar.Powers;

/// <summary>
/// 手不停：获得一个额外回合（本家 龙涎香 AmbergrisPower 同款实现）。
/// 引擎在回合收尾时问 Hook.ShouldTakeExtraTurn，返回 true 就多插一个我方回合，
/// 敌人不行动；用过一次即自减，所以它是「一次性额度」而不是常驻。
/// </summary>
public sealed class SiExtraTurnPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override string CustomPackedIconPath => "res://SiChar/art/si_extra_turn_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_extra_turn_big.png";


    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool ShouldTakeExtraTurn(Player player)
        => Amount > 0m && Owner != null && player == Owner.Player;

    public override async Task AfterTakingExtraTurn(Player player)
    {
        if (Owner != null && player == Owner.Player)
        {
            await PowerCmd.Decrement(this);
        }
    }
}
