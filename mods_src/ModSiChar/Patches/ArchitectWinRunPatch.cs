#nullable enable

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Runs;

namespace SiChar.Patches;

/// <summary>
/// The Architect's final event asks the character for a dialogue from a hard-coded table that only
/// knows the five vanilla characters. A modded character resolves to null, so TheArchitect.WinRun()
/// throws a NullReferenceException on its very first line (Dialogue.EndAttackers) and RunManager.WinRun()
/// is never reached - the run can never be won.
///
/// When the dialogue is null we run the exact same ending sequence the vanilla characters get
/// (player barrage -> architect counter-attack -> win), then clear the options so the "continue"
/// button cannot be clicked twice.
/// </summary>
[HarmonyPatch(typeof(TheArchitect), "WinRun")]
internal static class ArchitectWinRunPatch
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    private static readonly PropertyInfo? DialogueProperty =
        typeof(TheArchitect).GetProperty("Dialogue", BindingFlags.Instance | BindingFlags.NonPublic);

    private static readonly MethodInfo? AnimPlayerAttack =
        typeof(TheArchitect).GetMethod("AnimPlayerAttackIfNecessary", Private);

    private static readonly MethodInfo? AnimArchitectAttack =
        typeof(TheArchitect).GetMethod("AnimArchitectAttackIfNecessary", Private);

    private static readonly MethodInfo? ClearOptions =
        typeof(EventModel).GetMethod("ClearCurrentOptions", Private);

    private static bool Prefix(TheArchitect __instance, ref Task __result)
    {
        if (DialogueProperty?.GetValue(__instance) != null)
        {
            return true; // vanilla character with a real dialogue: leave the original path untouched.
        }

        if (AnimPlayerAttack == null || AnimArchitectAttack == null)
        {
            Log.Warn("[SiChar] Architect ending helpers not found; falling back to a bare win.");
            __result = BareWin(__instance);
            return false;
        }

        __result = WinWithoutDialogue(__instance);
        return false;
    }

    private static async Task WinWithoutDialogue(TheArchitect instance)
    {
        try
        {
            var barrage = (Task<bool>)AnimPlayerAttack!.Invoke(instance, new object[] { ArchitectAttackers.Both })!;
            await barrage;
            var retaliation = (Task)AnimArchitectAttack!.Invoke(instance, new object[] { ArchitectAttackers.Both })!;
            await retaliation;
            await RunManager.Instance.WinRun();
        }
        catch (Exception e)
        {
            Log.Error($"[SiChar] Architect ending failed for a modded character: {e}");
            await BareWin(instance);
            return;
        }

        ClearOptions?.Invoke(instance, null);
    }

    private static async Task BareWin(TheArchitect instance)
    {
        await RunManager.Instance.WinRun();
        ClearOptions?.Invoke(instance, null);
    }
}
