using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>修补：每触发 1 层墨痕，写意 Amount 层。</summary>
public sealed class SiMendPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_mend_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_mend_big.png";

    /// <summary>墨痕每消耗 1 层调用一次（SiInkMarkPower.ConsumeAndResolveWard）。</summary>
    internal static async Task Award(PlayerChoiceContext choiceContext, Creature? attacker, CardModel? source)
    {
        if (attacker?.Player == null)
        {
            return;
        }

        SiMendPower? power = attacker.GetPower<SiMendPower>();
        if (power == null || power.Amount <= 0m)
        {
            return;
        }

        power.Flash();
        await SiWriteIntent.Add(choiceContext, attacker.Player, power.Amount, source);
    }
}
