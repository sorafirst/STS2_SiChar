using System;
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
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 伏龙：寄生在敌人身上的倒计时。
/// Amount = 破体时的伤害；内部 _turnsLeft 从 2 开始，每经过该敌人的一个回合结束减 1，
/// 减到 0 时破体：先打宿主【Amount】，再对除宿主外所有可命中敌人打【Amount / 2】。
/// 宿主提前死亡时走 AfterDeath，只结算那一半的溅射（尸体不用再挨一次）。
/// 伤害一律 ValueProp.Unpowered —— 不吃力量/易伤这类增益，避免延迟炸弹被二次放大。
///
/// 时序与拆除都照抄原生 MagicBombPower / BurstPower：
/// ・爆炸放在 AfterSideTurnEnd，而不是 BeforeSideTurnStart —— 后者正处在回合开始的钩子派发里，
///   在里面改 Power 列表会把 CombatManager 的钩子游标弄坏（表现为下一回合 ClearBlock 时
///   Hook.IterateCombatHookListeners 抛 NRE，整场战斗 turn loop 直接死掉）。
/// ・宿主死亡时不在这里 Remove：死人身上的 Power 由引擎统一剥掉，重复 Remove 会二次触发
///   PowerRemoved 事件，同样会把战斗监听器表弄脏。
/// </summary>
public sealed class SiDragonPower : CustomPowerModel
{
    private const int FuseTurns = 2;

    private int _turnsLeft = FuseTurns;
    private bool _burst;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_dragon_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_dragon_big.png";

    /// <summary>同一敌人身上再贴一张时：伤害叠加、引线重置为 2 回合。</summary>
    public override Task AfterApplied(Creature applier, CardModel cardSource)
    {
        _turnsLeft = FuseTurns;
        _burst = false;
        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy || Owner == null || Owner.IsDead || _burst)
        {
            return;
        }

        if (!participants.Contains(Owner))
        {
            return;
        }

        _turnsLeft--;
        if (_turnsLeft > 0)
        {
            Flash();
            return;
        }

        await Burst(choiceContext, skipPrimary: false, removeSelf: true);
    }

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (Owner == null || creature != Owner || _burst)
        {
            return;
        }

        // 宿主先死：龙直接破体，只结算对其它敌人的那一半；自身由引擎随尸体清掉。
        await Burst(choiceContext, skipPrimary: true, removeSelf: false);
    }

    private async Task Burst(PlayerChoiceContext choiceContext, bool skipPrimary, bool removeSelf)
    {
        if (_burst || Owner == null)
        {
            return;
        }

        _burst = true;

        try
        {
            // 宿主已经死了：CombatState 只能走能力自己的那一份，别再读 Owner.CombatState
            // （尸体在移除流程里可能已经被摘下，读到 null 就会静默跳过整段溅射）。
            ICombatState? state = CombatState ?? Owner.CombatState;
            Creature dealer = state?.Players.FirstOrDefault()?.Creature ?? Owner;

            if (!skipPrimary && !Owner.IsDead)
            {
                Flash();
                await CreatureCmd.Damage(choiceContext, Owner, Amount, ValueProp.Unpowered, dealer);

                // 破体击杀：向手牌加入 3 张息壤。
                if (Owner.IsDead && state?.Players.FirstOrDefault() is { } killer)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        await SiXirang.CreateInHand(killer);
                    }
                }
            }

            decimal splash = Amount / 2m;

            // 不用 HittableEnemies：它内部会走 Hook.ShouldAllowHitting，
            // 而这里正处在 AfterDeath 的钩子派发途中，嵌套查询可能把刚死的宿主连带判成
            // 「不可命中」甚至整串返回空 —— 直接按 Enemies 过滤存活者最稳。
            List<Creature> others = state?.Enemies.Where(enemy => enemy != Owner && !enemy.IsDead).ToList()
                                    ?? new List<Creature>();
            Log.Info($"[SiChar][Dragon] burst amount={Amount} splash={splash} skipPrimary={skipPrimary} ownerDead={Owner.IsDead} others={others.Count}");

            if (splash > 0m)
            {
                foreach (Creature enemy in others)
                {
                    if (enemy == null || enemy.IsDead)
                    {
                        continue;
                    }

                    await CreatureCmd.Damage(choiceContext, enemy, splash, ValueProp.Unpowered, dealer);
                }
            }
        }
        catch (Exception ex)
        {
            // 任何异常都不许把战斗的 turn loop 带走：记日志、吞掉，让回合继续跑。
            Log.Error("[SiChar] SiDragonPower.Burst failed: " + ex);
        }

        if (!removeSelf || Owner == null || Owner.IsDead)
        {
            return;
        }

        try
        {
            if (IsMutable && Owner.Powers.Contains(this))
            {
                await PowerCmd.Remove(this);
            }
        }
        catch (Exception ex)
        {
            Log.Error("[SiChar] SiDragonPower remove failed: " + ex);
        }
    }
}
