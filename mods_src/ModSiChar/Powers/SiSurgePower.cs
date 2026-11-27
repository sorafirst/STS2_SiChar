using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 怒潮：每消耗 1 张息壤，获得 Layer 层力量。
/// 层数走 PowerStackType.Counter，所以两张怒潮是「一次消耗得 2 层力量」而不是「触发两次」，
/// 与禁区同构（那里是叠伤害，这里是叠力量）。
/// </summary>
public sealed class SiSurgePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_surge_power_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_surge_power_big.png";

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (!SiFuel.IsFuel(card) || Owner?.Player == null || card.Owner != Owner.Player)
        {
            return;
        }

        Flash();
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, Amount, Owner, null);
    }
}
