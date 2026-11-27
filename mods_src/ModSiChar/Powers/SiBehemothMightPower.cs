using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace SiChar.Powers;

/// <summary>
/// 巨兽之力：化物加速能力的载体。加层在卡牌 OnPlay 里一次结算完，
/// 这个能力只负责在场面上留痕（以及被回响复制、被驱散时行为正确），本身不带触发。
/// </summary>
public sealed class SiBehemothMightPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_behemoth_might_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_behemoth_might_big.png";
}
