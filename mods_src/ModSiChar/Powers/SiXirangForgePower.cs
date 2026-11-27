using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 喷涌的能力本体：每个我方回合开始时把 1 张息壤放进手牌。
/// 钩子是 AbstractModel.AfterSideTurnStart(side, participants, combatState)，
/// 与原版 BigHat（大帽子）同一写法：先确认 Owner.Creature 在 participants 里，
/// 再动手。息壤是衍生 Token 牌，靠 SiXirang.CreateInHand 走
/// CardPileCmd.AddGeneratedCardToCombat(PileType.Hand) 进手，而不是进抽牌堆。
/// </summary>
public sealed class SiXirangForgePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_xirang_forge_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_xirang_forge_big.png";

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        // PowerModel.Owner 是 Creature（不是 Player），所以参与者比对直接用 Owner；
        // 生成息壤需要 Player，走 Owner.Player。
        if (Owner == null || Owner.Player == null || participants == null || !participants.Contains(Owner))
        {
            return;
        }

        Flash();
        // Amount 是层数，默认 1；以后要调"每回合几张"只改卡上的 PowerVar。
        for (int i = 0; i < Amount; i++)
        {
            await SiXirang.CreateInHand(Owner.Player);
        }
    }
}
