#nullable enable
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Rooms;

namespace SiChar.Powers;

/// <summary>
/// 跑得快：战斗结束后回复 Amount 点生命。
/// 与 大嗓门 同一钩子、同一时机，先回血再结算房间奖励。
/// </summary>
public sealed class SiPartnerHealPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override string CustomPackedIconPath => "res://SiChar/art/si_partner_heal_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_partner_heal_big.png";


    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (Owner == null || Amount <= 0m)
        {
            return;
        }

        await CreatureCmd.Heal(Owner, Amount);
    }
}
