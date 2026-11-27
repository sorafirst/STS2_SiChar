#nullable enable
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace SiChar.Powers;

/// <summary>
/// 透支的债：下回合开始时少获得 Layer 点能量，然后自行移除。
/// 时序在 AfterPlayerTurnStart —— 引擎在 SetupPlayerTurn 里先 ResetEnergy（:889）再触发回合起点钩子（:923），
/// 所以这里扣的正是刚回满的那一份；只对持有者本人的回合生效（多人时别家回合不扣）。
/// </summary>
public sealed class SiOverdraftPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_overdraft_power_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_overdraft_power_big.png";

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == null || player != Owner?.Player)
        {
            return;
        }

        decimal debt = Amount;
        if (debt <= 0m)
        {
            await PowerCmd.Remove(this);
            return;
        }

        Flash();
        await PlayerCmd.LoseEnergy(debt, player);
        await PowerCmd.Remove(this);
    }
}
