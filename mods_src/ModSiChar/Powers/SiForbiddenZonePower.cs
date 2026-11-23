using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 禁区：能力牌本体，记录「每消耗一张息壤，对随机一名敌人造成多少伤害」。
/// 触发点用引擎现成的 AbstractModel.AfterCardExhausted（CardCmd.cs:246 广播给所有战斗监听者），
/// 因此封印吃掉息壤、息壤爆发烧掉息壤、以及未来任何消耗息壤的效果都会走同一条路径，
/// 不需要在每张卡里手写回调。
/// 伤害用 CreatureCmd.Damage + ValueProp.Unpowered：不吃力量、不吃易伤倍率，
/// 与原版 FlameBarrier / Hailstorm 这类「能力触发伤害」一致。
/// </summary>
public sealed class SiForbiddenZonePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_forbidden_zone_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_forbidden_zone_big.png";

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        // 只认息壤：其它牌被消耗不触发。
        if (!SiFuel.IsFuel(card))
        {
            return;
        }

        ICombatState combat = Owner?.CombatState;
        IReadOnlyList<Creature> enemies = combat?.HittableEnemies;
        if (Owner?.Player == null || enemies == null || enemies.Count == 0)
        {
            return;
        }

        Creature target = Owner.Player.RunState.Rng.CombatTargets.NextItem(enemies);
        if (target == null)
        {
            return;
        }

        Flash();
        await CreatureCmd.Damage(choiceContext, target, Amount, ValueProp.Unpowered, Owner);
    }
}
