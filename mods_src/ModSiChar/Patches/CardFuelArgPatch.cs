using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Patches;

/// <summary>
/// Feeds a "FuelFree" boolean into every card description so text can react to SiThrottle.
/// CardModel.AddExtraArgsToDescription is virtual; cards that override it (MadScience) skip this
/// hook, and none of them carry a fuel cost.
/// </summary>
[HarmonyPatch(typeof(CardModel), "AddExtraArgsToDescription")]
public static class CardFuelArgPatch
{
    private static void Postfix(CardModel __instance, LocString description)
    {
        if (__instance == null || description == null)
        {
            return;
        }

        description.Add("FuelFree", SiFuel.IsFuelFree(__instance));
    }
}
