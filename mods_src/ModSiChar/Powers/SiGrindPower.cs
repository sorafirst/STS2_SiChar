#nullable enable
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace SiChar.Powers;

/// <summary>
/// 研磨：墨痕的附加伤害 +Layer（默认 4 点 / 层）。
/// 数值由 SiInkMarkPower 在算加成时读取（挂在敌人身上的墨痕要问打伤害的人有没有研磨），
/// 本能力自身不结算任何东西，只持层数。
/// </summary>
public sealed class SiGrindPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_grind_power_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_grind_power_big.png";
}
