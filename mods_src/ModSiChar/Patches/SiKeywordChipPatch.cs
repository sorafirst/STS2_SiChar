#nullable enable
using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;
using SiChar.Cards;

namespace SiChar.Patches;

/// <summary>
/// 摘掉关键词芯片行（消耗。/虚无。/墨痕。/成长。/化物。…）。
/// 引擎（CardModel）与 BaseLib（AutoKeywordText）都会把关键词拼进描述正文；
/// 祀的卡面走「说明挂右侧悬停提示」的口径，正文只留效果。
/// 关键词本身仍留在 Keywords 上，HoverTipFactory 照旧生成悬停说明。
/// 只处理 SiCardModel，不碰本家卡。
/// </summary>
[HarmonyPatch]
public static class SiKeywordChipPatch
{
    private static MethodBase TargetMethod()
    {
        return typeof(CardModel)
            .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            .FirstOrDefault(m => m.Name == "GetDescriptionForPile" && m.GetParameters().Length == 3);
    }

    private static void Postfix(CardModel __instance, ref string __result)
    {
        if (__instance is not SiCardModel || string.IsNullOrEmpty(__result))
        {
            return;
        }

        string[] lines = __result.Split('\n');
        var kept = lines.Where(line => !IsKeywordChip(line)).ToArray();
        if (kept.Length != lines.Length)
        {
            __result = string.Join("\n", kept);
        }
    }

    /// <summary>短句 + 句号 + 无数字无占位符 = 关键词芯片行。</summary>
    private static bool IsKeywordChip(string line)
    {
        string t = line.Trim();
        if (t.Length == 0 || t.Length > 8)
        {
            return false;
        }

        if (!t.EndsWith("。", StringComparison.Ordinal))
        {
            return false;
        }

        foreach (char c in t)
        {
            if (char.IsDigit(c) || c == '{' || c == '}' || c == '[' || c == ']')
            {
                return false;
            }
        }

        return true;
    }
}
