using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 展卷：每打出 Threshold 张化物牌，回复 1 点能量。
/// Amount 显示的是「还差几次」的倒计时（和能力栏数字对齐，参考原版自动化）。
/// </summary>
public sealed class SiUnrollPower : CustomPowerModel
{
    public int Threshold { get; set; } = 3;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_unroll_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_unroll_big.png";

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card == null || Owner?.Player == null)
        {
            return;
        }

        if (!SiCreaUtil.IsCrea(cardPlay.Card))
        {
            return;
        }

        if (Amount > 1m)
        {
            await PowerCmd.Decrement(this);
            return;
        }

        Flash();
        await PlayerCmd.GainEnergy(1, Owner.Player);
        SetAmount(Threshold);
    }
}
