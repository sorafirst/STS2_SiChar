using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes;

namespace SiChar.Patches;

/// <summary>
/// 场景切换面包屑（临时诊断用）。火堆闪退的问题卡在「房间场景换代」这段，
/// 游戏自己不打日志，只能在这里补两条，用来判断崩溃落在 SetCurrentScene 之内还是之后。
/// </summary>
[HarmonyPatch(typeof(NSceneContainer), nameof(NSceneContainer.SetCurrentScene))]
internal static class SiSceneSwitchProbe
{
    public static bool Prepare() => AccessTools.Method(typeof(NSceneContainer), nameof(NSceneContainer.SetCurrentScene)) != null;

    private static void Prefix(NSceneContainer __instance, Control node)
    {
        try
        {
            Log.Info($"[SiChar][SCENE] begin oldChildren={__instance?.GetChildCount()} new={(node != null ? node.Name.ToString() : "<null>")}");
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][SCENE] probe prefix failed: " + e.Message);
        }
    }

    private static void Postfix(NSceneContainer __instance, Control node)
    {
        try
        {
            Log.Info($"[SiChar][SCENE] done new={(node != null ? node.Name.ToString() : "<null>")}");
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][SCENE] probe postfix failed: " + e.Message);
        }
    }
}
