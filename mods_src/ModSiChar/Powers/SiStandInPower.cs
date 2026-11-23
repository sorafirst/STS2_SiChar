#nullable enable
using MegaCrit.Sts2.Core.Models;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Powers;

/// <summary>
/// 替身：你受到的下一次伤害，改由随机一个可命中敌人承受。
/// 走 ModifyUnblockedDamageTarget —— 这个钩子拿到的就是「格挡之后剩下的那一截」，
/// 所以你的格挡照常生效，只有穿透部分被转走（与需求里「先扣格挡再转剩余」一致）。
/// 触发一次即自减；如果场上没有别的敌人，原样打在自己身上。
/// </summary>
public sealed class SiStandInPower : CustomPowerModel
{
    private bool _redirected;

    public override PowerType Type => PowerType.Buff;

    public override string CustomPackedIconPath => "res://SiChar/art/si_stand_in_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_stand_in_big.png";


    public override PowerStackType StackType => PowerStackType.Counter;

    public override Creature ModifyUnblockedDamageTarget(
        Creature target,
        decimal amount,
        ValueProp props,
        Creature? dealer)
    {
        if (Owner?.CombatState == null || Owner.Player == null || Amount <= 0m || target != Owner)
        {
            return target;
        }

        var enemies = Owner.CombatState.HittableEnemies.Where(c => c.IsAlive).ToList();
        if (enemies.Count == 0)
        {
            return target;
        }

        _redirected = true;
        return Owner.Player.RunState.Rng.CombatTargets.NextItem(enemies);
    }

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (!_redirected || target == Owner)
        {
            return;
        }

        _redirected = false;
        Flash();
        await PowerCmd.Decrement(this);
    }
}
