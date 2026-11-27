using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>展卷：每打出 Amount 张化物牌，回复 1 点能量。</summary>
public sealed class SiUnrollPower : CustomPowerModel
{
    private int _count;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_write_intent_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_write_intent_big.png";

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card == null || Owner?.Player == null || Amount <= 0m)
        {
            return;
        }

        if (!SiCreaUtil.IsCrea(cardPlay.Card))
        {
            return;
        }

        _count++;
        if (_count < (int)Amount)
        {
            return;
        }

        _count = 0;
        Flash();
        await PlayerCmd.GainEnergy(1, Owner.Player);
    }
}
