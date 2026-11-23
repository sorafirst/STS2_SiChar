#nullable enable
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Powers;

/// <summary>
/// 墨守：每触发 1 层墨痕，给持有者 1 次 Amount 点格挡。
/// 由 SiInkMarkPower 在扣层之后调用 TriggerBlock —— 那里才知道「这一层是真的被吃掉了」。
/// 层数（Amount）就是每次触发的格挡量，多张墨守叠起来线性相加。
/// </summary>
public sealed class SiInkWardPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_ink_ward_power_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_ink_ward_power_big.png";

    /// <summary>墨痕被触发一次（扣掉 1 层）后调用；没有这张能力就什么都不做。</summary>
    public async Task TriggerBlock(PlayerChoiceContext choiceContext)
    {
        if (Owner == null || Amount <= 0m)
        {
            return;
        }

        Flash();
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }

    /// <summary>从攻击者身上取墨守并结算一次；攻击者为空或没这张能力时安全返回。</summary>
    public static async Task Resolve(PlayerChoiceContext choiceContext, Creature? attacker)
    {
        if (attacker == null)
        {
            return;
        }

        SiInkWardPower? ward = attacker.GetPower<SiInkWardPower>();
        if (ward == null)
        {
            return;
        }

        await ward.TriggerBlock(choiceContext);
    }
}
