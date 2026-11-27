using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;
using SiChar.Characters;
using SiChar.Visuals;

namespace SiChar.Patches;

/// <summary>
/// 受击 / 攻击 / 施法 / 能力：引擎每次调 NCreature.SetAnimationTrigger 都补一刀。
/// 只对祀的视觉节点生效，别人（原版角色走 Spine）一律不碰。
/// </summary>
[HarmonyPatch(typeof(NCreature), nameof(NCreature.SetAnimationTrigger))]
public static class SiCreatureTriggerPatch
{
    public static void Postfix(NCreature __instance, string trigger)
    {
        try
        {
            if (__instance?.Entity?.Player?.Character is SiCharacter)
            {
                // 攻击交给剑：角色保持 idle，剑自己飞出去斩（TryStrike 返回 false 才回退到角色攻击帧）
                if (string.Equals(trigger, "Attack", StringComparison.OrdinalIgnoreCase) && SiWeaponOrbit.TryStrike(__instance))
                {
                    return;
                }

                SiSpriteAnim.Play(__instance, trigger);
            }
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][ANIM] trigger hook failed: " + e.Message);
        }
    }
}

/// <summary>
/// 阵亡：StartDeathAnim 里 "Dead" 只在 _spineAnimator != null 时才会发，
/// 自定义视觉永远收不到，所以单独挂一次。
/// </summary>
[HarmonyPatch(typeof(NCreature), nameof(NCreature.StartDeathAnim))]
public static class SiCreatureDeathAnimPatch
{
    public static void Postfix(NCreature __instance)
    {
        try
        {
            if (__instance?.Entity?.Player?.Character is SiCharacter)
            {
                SiSpriteAnim.Play(__instance, "Dead");
            }
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][ANIM] death hook failed: " + e.Message);
        }
    }
}
