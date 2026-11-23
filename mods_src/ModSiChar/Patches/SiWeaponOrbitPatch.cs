using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using SiChar.Audio;
using SiChar.Characters;
using SiChar.Visuals;

namespace SiChar.Patches;

/// <summary>
/// 战斗里给祀挂一把环绕飞行的武器（玉中身）。
/// 挂点选 NCreature._Ready 之后：此时 Visuals 已经 AddChild 完毕，AnimatedSprite2D 可查。
/// </summary>
[HarmonyPatch(typeof(NCreature), "_Ready")]
public static class SiWeaponOrbitPatch
{
    public static bool Prepare() => AccessTools.Method(typeof(NCreature), "_Ready") != null;

    public static void Postfix(NCreature __instance)
    {
        try
        {
            if (__instance?.Entity?.Player?.Character is SiCharacter)
            {
                SiSpriteAnim.Track(__instance);
                SiWeaponOrbit.Attach(__instance);
            }
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] ready hook failed: " + e.Message);
        }
    }
}

/// <summary>
/// 每帧推进环绕武器。
/// 不能用 Node2D 子类的 _Process 好处方：本工程不跑 Godot 源生成器，子类的虚方法不会被引擎调用。
/// NRun 在整个跑局期间常驻，且它自己的 _Process 是引擎正常调用的托管方法，挂在它后面最稳。
/// </summary>
[HarmonyPatch(typeof(NRun), "_Process")]
public static class SiWeaponOrbitTickPatch
{
    /// <summary>方法名对不上就整体跳过，避免 PatchAll 抛异常把其它补丁一起带停。</summary>
    public static bool Prepare() => AccessTools.Method(typeof(NRun), "_Process") != null;

    public static void Postfix(double delta)
    {
        try
        {
            SiWeaponOrbit.TickAll((float)delta);
            SiSpriteAnim.EnsureIdleTick();
            SiMusicController.TickDuck();
            SiBossPhaseMusic.Tick();
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] tick hook failed: " + e.Message);
        }
    }
}

/// <summary>
/// 第二驱动点：战斗里一定在跑的 NTargetManager。
/// 万一 NRun 在某个流程里被暂停（树暂停会停掉它的 _Process），这里还能推进；
/// TickAll 内部按 Engine.GetProcessFrames() 去重，不会跑两倍速。
/// </summary>
[HarmonyPatch(typeof(NTargetManager), "_Process")]
public static class SiWeaponOrbitCombatTickPatch
{
    public static bool Prepare() => AccessTools.Method(typeof(NTargetManager), "_Process") != null;

    public static void Postfix(double delta)
    {
        try
        {
            SiWeaponOrbit.TickAll((float)delta);
            SiSpriteAnim.EnsureIdleTick();
            SiMusicController.TickDuck();
            SiBossPhaseMusic.Tick();
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] combat tick hook failed: " + e.Message);
        }
    }
}

/// <summary>
/// 攻击目标捕获：TriggerAnim 只带「攻击者 + 动画名」，不带目标。
/// 所以在 AttackCommand.Execute 入口先把这次攻击的目标列表记下来，
/// 等 NCreature.SetAnimationTrigger("Attack") 到来时由剑取用。
/// 只读不改返回值、不消耗 Rng，不影响联机状态同步。
/// </summary>
[HarmonyPatch(typeof(AttackCommand), "Execute")]
public static class SiWeaponAttackNotePatch
{
    public static bool Prepare() => AccessTools.Method(typeof(AttackCommand), "Execute") != null;

    public static void Prefix(AttackCommand __instance)
    {
        try
        {
            SiWeaponOrbit.NoteAttack(__instance);
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] attack note hook failed: " + e.Message);
        }
    }
}

/// <summary>
/// 不走 AttackCommand 的攻击牌（直接 CreatureCmd.Damage，比如 0 费打 6 的起笔）
/// 引擎不会替它们触发角色攻击动作，剑就完全不动。这里在伤害落地的同一帧补一次剑击。
/// 只挂最底层那个重载（其它 9 个重载都会汇入它），用 110ms 窗口避开
/// AttackCommand 已经触发过的那一次，不会双重出手。
/// </summary>
[HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.Damage), new Type[]
{
    typeof(PlayerChoiceContext),
    typeof(IEnumerable<DamageTargetData>),
    typeof(decimal),
    typeof(ValueProp),
    typeof(Creature),
    typeof(CardModel),
    typeof(CardPlay),
    typeof(ModifyDamageHookType),
})]
public static class SiWeaponDamageStrikePatch
{
    public static bool Prepare()
    {
        return AccessTools.Method(
            typeof(CreatureCmd),
            nameof(CreatureCmd.Damage),
            new Type[]
            {
                typeof(PlayerChoiceContext),
                typeof(IEnumerable<DamageTargetData>),
                typeof(decimal),
                typeof(ValueProp),
                typeof(Creature),
                typeof(CardModel),
                typeof(CardPlay),
                typeof(ModifyDamageHookType),
            }) != null;
    }

    public static void Prefix(IEnumerable<DamageTargetData>? targetData, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        try
        {
            SiWeaponOrbit.TryStrikeFromDamage(cardSource, cardPlay, dealer, targetData?.Select(t => t.target));
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] damage strike hook failed: " + e.Message);
        }
    }
}
/// <summary>
/// 受击反应：引擎在伤害结算完（含格挡判定）后调 Hook.AfterDamageReceived，
/// DamageResult 里有 BlockedDamage / UnblockedDamage —— 正好用来区分
/// 「完全挡住 → 横剑格挡」与「破盾掉血 → 被弹开」。
/// 只挂静态 Hook（纯事件，不进模型钩子链，不影响联机状态）。
/// </summary>
[HarmonyPatch(typeof(Hook), "AfterDamageReceived", new Type[]
{
    typeof(PlayerChoiceContext),
    typeof(IRunState),
    typeof(ICombatState),
    typeof(Creature),
    typeof(DamageResult),
    typeof(ValueProp),
    typeof(Creature),
    typeof(CardModel),
})]
public static class SiWeaponGuardPatch
{
    public static bool Prepare()
    {
        return AccessTools.Method(
            typeof(Hook),
            "AfterDamageReceived",
            new Type[]
            {
                typeof(PlayerChoiceContext),
                typeof(IRunState),
                typeof(ICombatState),
                typeof(Creature),
                typeof(DamageResult),
                typeof(ValueProp),
                typeof(Creature),
                typeof(CardModel),
            }) != null;
    }

    public static void Prefix(Creature target, DamageResult result, Creature? dealer)
    {
        try
        {
            SiWeaponOrbit.OnDamaged(target, result, dealer);
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] guard patch failed: " + e.Message);
        }
    }
}
