using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Managers;

namespace SiChar.Patches;

/// <summary>
/// 自定义角色「打赢精英/Boss 后卡住」的兜底补丁。
///
/// 本体 ProgressSaveManager 里这三个方法对角色类型是**硬编码 switch**：
///   CheckFifteenElitesDefeatedEpoch / CheckFifteenBossesDefeatedEpoch / ObtainCharUnlockEpoch
/// 不认识的角色直接 throw new ArgumentOutOfRangeException("character", character, null)。
/// 它在 UpdateAfterCombatWon 里被调用，异常会打断「战斗结束」那条 async 链 ——
/// 表现不是闪退，而是**战斗结算卡死**（玩家截图：精英已死、界面还停在战斗里）。
///
/// BaseLib 本来给这三个方法加了 prefix：只要角色 implements ICustomModel 就跳过。
/// 但有些角色 mod 没走 BaseLib 的基类（例如 Cerydra 直接继承 CharacterModel），
/// 于是绕过保护、在第一次打赢精英时炸。
/// 这里补一层：只要角色不是本体的 7 个角色，一律跳过这三个检查（等价于「该角色没有编年史解锁」）。
/// 我们自己的祀走 PlaceholderCharacterModel → CustomCharacterModel → ICustomModel，本来就没事，
/// 这层是替装了别人的角色 mod 的玩家兜底。
/// </summary>
internal static class SiEpochSafety
{
    private static readonly string[] VanillaCharacters =
    {
        "Ironclad", "Silent", "Regent", "Defect", "Necrobinder", "Fool", "Deprived"
    };

    public static bool IsVanilla(Player? localPlayer)
    {
        CharacterModel? character = localPlayer?.Character;
        if (character == null)
        {
            return true;
        }

        for (Type? type = character.GetType(); type != null && type != typeof(CharacterModel); type = type.BaseType)
        {
            if (Array.IndexOf(VanillaCharacters, type.Name) >= 0)
            {
                return true;
            }
        }

        return false;
    }
}

[HarmonyPatch(typeof(ProgressSaveManager), "CheckFifteenElitesDefeatedEpoch")]
internal static class SiEliteEpochSafetyPatch
{
    private static bool Prefix(Player localPlayer) => SiEpochSafety.IsVanilla(localPlayer);
}

[HarmonyPatch(typeof(ProgressSaveManager), "CheckFifteenBossesDefeatedEpoch")]
internal static class SiBossEpochSafetyPatch
{
    private static bool Prefix(Player localPlayer) => SiEpochSafety.IsVanilla(localPlayer);
}

[HarmonyPatch(typeof(ProgressSaveManager), "ObtainCharUnlockEpoch")]
internal static class SiCharUnlockEpochSafetyPatch
{
    private static bool Prefix(Player localPlayer) => SiEpochSafety.IsVanilla(localPlayer);
}
