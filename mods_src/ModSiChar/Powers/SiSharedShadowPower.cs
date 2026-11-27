#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Patches.Localization;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Powers;

/// <summary>
/// 山河共影的记账：定身那一回合起，记录这名敌人掉的血，
/// 到它第三个回合开始时一次性结算 记录值 × Ratio（未升级 50%，升级 75%）。
/// 结算走 Unblockable | Unpowered —— 不吃格挡、不吃力量/虚弱，纯按账本结账。
/// 结算前先摘掉自己，避免这笔伤害被自己再记一遍。
/// 结算时目标已死则转嫁给另一个敌人；场上没有敌人就作废。
/// </summary>
public sealed class SiSharedShadowPower : CustomPowerModel, IAddDumbVariablesToPowerDescription
{
    private decimal _recorded;
    private int _enemyTurns;

    /// <summary>结算比例，由 山河共影 在挂载时写入（0.5 / 0.75）。</summary>
    public decimal Ratio { get; set; } = 0.5m;

    public override PowerType Type => PowerType.Debuff;

    public override string CustomPackedIconPath => "res://SiChar/art/si_shared_shadow_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_shared_shadow_big.png";


    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>状态栏直接显示已记录的血量，玩家不用自己算账。</summary>
    public override int DisplayAmount => (int)_recorded;

    public void AddDumbVariablesToPowerDescription(LocString description)
    {
        description.Add("Recorded", ((int)_recorded).ToString());
        description.Add("Percent", ((int)(Ratio * 100m)).ToString());
    }

    public override Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (Owner != null && creature == Owner && delta < 0m)
        {
            _recorded -= delta;
        }

        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (Owner == null || side != CombatSide.Enemy)
        {
            return;
        }

        _enemyTurns++;
        if (_enemyTurns < 3)
        {
            return;
        }

        await Settle(combatState);
    }

    /// <summary>
    /// 账本主人先死了：把记录值与剩余回合数原样交给另一个敌人。
    /// 否则能力随尸体一起被清掉，这笔账就等于没记。
    /// AfterDeath 在 RemoveAllPowersAfterDeath 之前派发，所以这里还能读到 _recorded。
    /// </summary>
    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (Owner == null || creature != Owner || _recorded <= 0m || CombatState == null)
        {
            return;
        }

        Creature? heir = CombatState.HittableEnemies.FirstOrDefault(c => c != creature && !c.IsDead);
        if (heir == null)
        {
            return;
        }

        SiSharedShadowPower? next = await PowerCmd.Apply<SiSharedShadowPower>(choiceContext, heir, 1m, null, null);
        if (next == null || next == this)
        {
            return;
        }

        next.Ratio = Ratio;
        next._recorded = _recorded;
        next._enemyTurns = _enemyTurns;
    }

    private async Task Settle(ICombatState combatState)
    {
        Creature? target = combatState.HittableEnemies.Contains(Owner!)
            ? Owner
            : combatState.HittableEnemies.FirstOrDefault();
        decimal amount = Math.Floor(_recorded * Ratio);

        await PowerCmd.Remove(this);

        if (target != null && amount > 0m)
        {
            await CreatureCmd.Damage(new BlockingPlayerChoiceContext(), target, amount, ValueProp.Unblockable | ValueProp.Unpowered, null, null);
        }
    }
}
