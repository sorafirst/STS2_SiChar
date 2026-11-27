#nullable enable
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Rooms;

namespace SiChar.Powers;

/// <summary>
/// 大嗓门：战斗结束后获得 Amount 金币，然后自毁。
/// 挂在 AfterCombatEnd（Hook.AfterCombatEnd → AbstractModel.AfterCombatEnd）。
/// </summary>
public sealed class SiPartnerGoldPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override string CustomPackedIconPath => "res://SiChar/art/si_partner_gold_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_partner_gold_big.png";


    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (Owner?.Player == null || Amount <= 0m)
        {
            return;
        }

        await PlayerCmd.GainGold(Amount, Owner.Player);
    }
}
