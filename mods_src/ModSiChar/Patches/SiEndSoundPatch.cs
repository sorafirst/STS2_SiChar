using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using SiChar.Audio;
using SiChar.Characters;

namespace SiChar.Patches;

/// <summary>
/// 战斗级结算语音：每场战斗打完就响，不等整局结算。
///
/// 胜利挂点 = Hook.AfterCombatVictory(IRunState, ICombatState?, CombatRoom)，
/// 由 CombatManager.EndCombatInternal 在击败全部敌人后调用，一场只走一次；
/// 失败挂点 = CombatManager.HandlePlayerDeath(CombatId?, Player)，角色真正死掉那一刻触发。
///
/// 两个挂点都只认本地玩家的祀：多人局里别人玩祀、我玩别的角色时，我这边不该响。
/// 音效失败一律不抛 —— 语音是装饰，不能拖累战斗流程。
/// </summary>
[HarmonyPatch(typeof(Hook), "AfterCombatVictory")]
public static class SiCombatVictorySoundPatch
{
    public static void Postfix(IRunState runState, ICombatState? combatState, CombatRoom room)
    {
        try
        {
            Player? me = LocalContext.GetMe(runState);
            if (me != null && me.Character is SiCharacter)
            {
                SiEndSound.PlayVictory();
            }
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][SFX] victory hook failed: " + e.Message);
        }
    }
}

[HarmonyPatch(typeof(CombatManager), "HandlePlayerDeath")]
public static class SiCombatDefeatSoundPatch
{
    public static void Postfix(Player player)
    {
        try
        {
            if (player == null || player.Character is not SiCharacter)
            {
                return;
            }

            Player? me = LocalContext.GetMe(player.RunState);
            if (me == player)
            {
                SiEndSound.PlayDefeat();
            }
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][SFX] defeat hook failed: " + e.Message);
        }
    }
}

