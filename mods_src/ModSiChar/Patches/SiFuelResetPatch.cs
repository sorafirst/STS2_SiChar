using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using SiChar.Cards;

namespace SiChar.Patches;

/// <summary>
/// 战斗开始时清掉上一场留下的「改造」标记：牌组里的牌实例是跨战斗复用的，
/// 标记不清的话下一场那张牌会一直要求燃料（它身上的 SiRangXiPower 早就随上一场清掉了）。
/// 节流的免燃料额度不走这里 —— 它已经改成 SiThriftPower 的层数，能力本身只在本场战斗里存在。
/// </summary>
[HarmonyPatch(typeof(CombatManager), nameof(CombatManager.SetUpCombat))]
public static class SiFuelResetPatch
{
    public static bool Prepare() => AccessTools.Method(typeof(CombatManager), nameof(CombatManager.SetUpCombat)) != null;

    public static void Postfix()
    {
        SiFuel.ResetRangXi();
    }
}
