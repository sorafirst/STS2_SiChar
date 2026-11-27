using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;
using SiChar.Audio;

namespace SiChar.Patches;

/// <summary>
/// Boss 第二阶段的三处探测点。本家没有统一的阶段事件，只能贴着「血量变化 / 生物移除 / 结束回合」
/// 这三个必经点做轮询，每次调用 SiBossPhase.Detect 只遍历一遍生物列表，代价可以忽略。
/// </summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCurrentHpChanged))]
public static class SiBossPhaseHpChangedPatch
{
    public static void Postfix()
    {
        SiBossPhaseMusic.Evaluate();
    }
}

[HarmonyPatch(typeof(CombatManager), nameof(CombatManager.RemoveCreature), new Type[] { typeof(Creature) })]
public static class SiBossPhaseCreatureRemovedPatch
{
    public static bool Prepare()
    {
        // v0.113.0 起 CombatManager.RemoveCreature 多了一个 private 的 (Creature, CombatState) 重载，
        // 只写方法名会让 Harmony 报 "Ambiguous match" 并把整轮 PatchAll 一起带停（其它补丁全部装不上）。
        return AccessTools.Method(typeof(CombatManager), nameof(CombatManager.RemoveCreature), new Type[] { typeof(Creature) }) != null;
    }

    public static void Postfix()
    {
        SiBossPhaseMusic.Evaluate();
    }
}

[HarmonyPatch(typeof(CombatManager), nameof(CombatManager.SetReadyToEndTurn))]
public static class SiBossPhaseTurnEndPatch
{
    public static void Postfix()
    {
        SiBossPhaseMusic.Evaluate();
    }
}
