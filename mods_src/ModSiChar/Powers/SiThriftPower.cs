using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace SiChar.Powers;

/// <summary>
/// 节流：接下来这么多次「需要消耗息壤」的牌可以不烧息壤直接打出（层数 = 剩余次数）。
/// 状态栏可见，层数就是还剩几次；SiFuel.Pay 真正省下燃料时扣 1 层，扣完能力消失。
/// 额度记在能力上而不是静态字段：战斗结束能力自然清掉，不会跨战斗减免消耗。
/// </summary>
public sealed class SiThriftPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_throttle_power_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_throttle_power_big.png";
}
