using System.Collections.Generic;
using System.Linq;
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
/// 多张展卷**分开计算**（参考原版自动化）：每张各有自己的倒计时，
/// 能力栏数字显示最接近触发的那一张（最小值）。
/// </summary>
public sealed class SiUnrollPower : CustomPowerModel
{
    private readonly List<int> _remaining = new();

    public int Threshold { get; set; } = 3;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_unroll_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_unroll_big.png";

    /// <summary>新打出一张展卷：加一个独立倒计时。</summary>
    internal void AddCounter(int threshold)
    {
        Threshold = threshold;
        _remaining.Add(threshold);
        Sync();
    }

    private void Sync()
    {
        if (_remaining.Count > 0)
        {
            SetAmount(_remaining.Min());
        }
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card == null || Owner?.Player == null || _remaining.Count == 0)
        {
            return;
        }

        if (!SiCreaUtil.IsCrea(cardPlay.Card))
        {
            return;
        }

        int gained = 0;
        for (int i = 0; i < _remaining.Count; i++)
        {
            _remaining[i]--;
            if (_remaining[i] <= 0)
            {
                _remaining[i] = Threshold;
                gained++;
            }
        }

        Sync();

        for (int i = 0; i < gained; i++)
        {
            Flash();
            await PlayerCmd.GainEnergy(1, Owner.Player);
        }
    }
}
