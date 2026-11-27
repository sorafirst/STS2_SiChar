using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 巨兽心脏：能力本体，记录「每张手牌息壤换算成多少格挡」。
/// 触发点用 BeforeSideTurnEndEarly —— 与覆甲（PlatingPower）同一阶段，
/// 早于回合结束的伤害结算，也早于手牌弃置，所以能数到还没被打出的息壤。
/// 格挡用 ValueProp.Unpowered：不受力量/敏捷影响，只受当前 Amount 与手牌张数控制。
/// </summary>
public sealed class SiBeastHeartPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_beast_heart_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_beast_heart_big.png";

    public override async Task BeforeSideTurnEndEarly(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (Owner?.Player == null || !participants.Contains(Owner))
        {
            return;
        }

        // 息壤带「保留」，回合结束时仍留在手里，正好是这张牌要数的对象。
        int fuel = CardPile.GetCards(Owner.Player, PileType.Hand).OfType<SiXirang>().Count();
        if (fuel <= 0)
        {
            return;
        }

        Flash();
        await CreatureCmd.GainBlock(Owner, Amount * fuel, ValueProp.Unpowered, null);
    }
}
