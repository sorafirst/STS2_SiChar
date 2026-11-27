using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace SiChar.Powers;

/// <summary>
/// 过载：本回合所有需要消耗息壤的牌，消耗量 +Layer。
/// 层数由 SiFuel.Extra 读，付账时并进 cost；本回合结束即自我移除 ——
/// 挂在 AfterPlayerTurnStart 上而不是回合结束，是因为「本回合」从玩家回合开始重新计时，
/// 回合结束时移除会让下一个回合的开局牌错吃到加成。
/// </summary>
public sealed class SiOverloadPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_overload_power_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_overload_power_big.png";

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == null || player != Owner?.Player)
        {
            return;
        }

        await PowerCmd.Remove(this);
    }
}
