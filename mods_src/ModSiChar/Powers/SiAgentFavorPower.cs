#nullable enable
using MegaCrit.Sts2.Core.Models;
using System.Linq;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Powers;

/// <summary>
/// 代理人的眷顾：身上挂着任意 Debuff Power 的敌人，受到的伤害 ×1.5。
/// 判定取 PowerType.Debuff 全集 —— 虚弱、易伤、墨痕、定身记录、流电都算，
/// 所以这既是墨痕流的放大器，也是减益流的收口牌。
/// </summary>
public sealed class SiAgentFavorPower : CustomPowerModel
{
    private const decimal Multiplier = 1.5m;

    public override PowerType Type => PowerType.Buff;

    public override string CustomPackedIconPath => "res://SiChar/art/si_agent_favor_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_agent_favor_big.png";


    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target == null || Amount <= 0m || target == Owner)
        {
            return 1m;
        }

        bool afflicted = target.Powers.Any(p => p.Type == PowerType.Debuff);
        return afflicted ? Multiplier : 1m;
    }
}
