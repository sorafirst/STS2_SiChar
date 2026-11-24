using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 画意（原同气连枝）：每个我方回合开始时，写意 Amount 层。
/// </summary>
public sealed class SiHuayiPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_write_intent_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_write_intent_big.png";

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner?.Player == null || player != Owner.Player || Amount <= 0m)
        {
            return;
        }

        await SiWriteIntent.Add(choiceContext, Owner.Player, Amount, null);
    }
}
