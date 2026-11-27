using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Models.Events;

namespace SiChar.Patches;

/// <summary>
/// 让 9 位先古之民认得祀。
///
/// 游戏里每个先古之民的对话是**硬编码**在它自己的 DefineDialogues() 里的（CharacterDialogues
/// 字典只登记了 5 个原版角色），所以自定义角色光写本地化是不会被调用的：
///   AncientDialogueSet.GetValidDialogues(characterId) 查不到就退到 ANY 通用对白，
///   而建筑师（TheArchitect）连 ANY 都没有 → 我们的角色见建筑师一句话都没有。
/// 这里用 Harmony 后缀往每个 DialogueSet 里补一条 SICHAR-SI_CHARACTER。
/// DialogueSet 属性里 DefineDialogues() 之后紧接着 PopulateLocKeys()，所以后缀注入的
/// 对话会被正常解析成 ancients 表里的 <先古>.talk.SICHAR-SI_CHARACTER.X-Y[r].ancient|char。
/// </summary>
internal static class SiAncientDialogue
{
    public const string CharEntry = "SICHAR-SI_CHARACTER";

    /// <summary>访问次数 0 / 1 / 4 与台行数（数组下标即本地化键里的组号）。</summary>
    private static AncientDialogue Make(int visit, int lines, ArchitectAttackers end)
    {
        string[] sfx = new string[lines];
        for (int i = 0; i < lines; i++)
        {
            // 空字符串 = 这一行没有配音；行数由 sfx 个数决定（见 AncientDialogue 构造注释）。
            sfx[i] = "";
        }

        return new AncientDialogue(sfx)
        {
            VisitIndex = visit,
            EndAttackers = end
        };
    }

    public static void Add(AncientDialogueSet? set, (int Visit, int Lines) first, (int Visit, int Lines) repeat, (int Visit, int Lines) later, bool architect = false)
    {
        if (set == null || set.CharacterDialogues.ContainsKey(CharEntry))
        {
            return;
        }

        ArchitectAttackers end = architect ? ArchitectAttackers.Both : ArchitectAttackers.None;
        set.CharacterDialogues[CharEntry] = new List<AncientDialogue>
        {
            Make(first.Visit, first.Lines, end),
            Make(repeat.Visit, repeat.Lines, end),
            Make(later.Visit, later.Lines, end)
        };
    }
}

[HarmonyPatch(typeof(Neow), "DefineDialogues")]
internal static class SiNeowDialoguePatch
{
    private static void Postfix(ref AncientDialogueSet __result)
        => SiAncientDialogue.Add(__result, (0, 3), (1, 1), (4, 3));
}

[HarmonyPatch(typeof(Darv), "DefineDialogues")]
internal static class SiDarvDialoguePatch
{
    private static void Postfix(ref AncientDialogueSet __result)
        => SiAncientDialogue.Add(__result, (0, 3), (1, 1), (4, 3));
}

[HarmonyPatch(typeof(Nonupeipe), "DefineDialogues")]
internal static class SiNonupeipeDialoguePatch
{
    private static void Postfix(ref AncientDialogueSet __result)
        => SiAncientDialogue.Add(__result, (0, 3), (1, 1), (4, 3));
}

[HarmonyPatch(typeof(Orobas), "DefineDialogues")]
internal static class SiOrobasDialoguePatch
{
    private static void Postfix(ref AncientDialogueSet __result)
        => SiAncientDialogue.Add(__result, (0, 3), (1, 1), (4, 3));
}

[HarmonyPatch(typeof(Pael), "DefineDialogues")]
internal static class SiPaelDialoguePatch
{
    private static void Postfix(ref AncientDialogueSet __result)
        => SiAncientDialogue.Add(__result, (0, 3), (1, 1), (4, 3));
}

[HarmonyPatch(typeof(Tanx), "DefineDialogues")]
internal static class SiTanxDialoguePatch
{
    private static void Postfix(ref AncientDialogueSet __result)
        => SiAncientDialogue.Add(__result, (0, 3), (1, 1), (4, 3));
}

[HarmonyPatch(typeof(Tezcatara), "DefineDialogues")]
internal static class SiTezcataraDialoguePatch
{
    private static void Postfix(ref AncientDialogueSet __result)
        => SiAncientDialogue.Add(__result, (0, 3), (1, 1), (4, 3));
}

[HarmonyPatch(typeof(Vakuu), "DefineDialogues")]
internal static class SiVakuuDialoguePatch
{
    private static void Postfix(ref AncientDialogueSet __result)
        => SiAncientDialogue.Add(__result, (0, 2), (1, 1), (4, 3));
}

[HarmonyPatch(typeof(TheArchitect), "DefineDialogues")]
internal static class SiArchitectDialoguePatch
{
    private static void Postfix(ref AncientDialogueSet __result)
        => SiAncientDialogue.Add(__result, (0, 3), (1, 2), (2, 3), architect: true);
}
