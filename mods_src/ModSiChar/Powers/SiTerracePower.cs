using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Powers;

/// <summary>
/// 地垒：回合开始时格挡不消失，但最多只留 Layer 点。
/// 抄的是 SturdyClamp（原版坚固夹钳）的路径：ShouldClearBlock 拦住清空，
/// AfterPreventingBlockClear 再把超出上限的部分扣掉 —— 所以上限是「留下 8 点」而不是「锁死 8 点」，
/// 本回合叠到 30 点，回合结束仍然只剩 8 点。
/// </summary>
public sealed class SiTerracePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_terrace_power_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_terrace_power_big.png";

    public override bool ShouldClearBlock(Creature creature) => creature != Owner;

    public override async Task AfterPreventingBlockClear(AbstractModel preventer, Creature creature)
    {
        if (preventer != this || creature != Owner)
        {
            return;
        }

        int block = creature.Block;
        if (block <= 0)
        {
            return;
        }

        Flash();
        if (block > Amount)
        {
            await CreatureCmd.LoseBlock(new BlockingPlayerChoiceContext(), creature, block - Amount, null);
        }
    }
}
