using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace SiChar.Patches;

/// <summary>
/// Vanilla NMerchantCharacter._Ready() wraps GetChild(0) in new MegaSprite(...), whose constructor
/// throws unless that node is literally a SpineSprite. Our shop scene is a plain Node2D + Sprite2D,
/// so the original is skipped and the shop keeps loading; the portrait is static, which is all we want.
/// Vanilla characters keep their SpineSprite child and take the original path untouched.
/// </summary>
[HarmonyPatch(typeof(NMerchantCharacter), "_Ready")]
internal static class MerchantSpriteReadyPatch
{
    private static bool Prefix(NMerchantCharacter __instance)
    {
        if (!GodotObject.IsInstanceValid(__instance) || __instance.GetChildCount(false) == 0)
        {
            return true;
        }

        Node first = __instance.GetChild(0, false);
        return first != null && first.GetClass() == "SpineSprite";
    }
}
