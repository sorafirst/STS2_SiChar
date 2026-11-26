using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using SiChar.Skin3D;

namespace SiChar.Patches;

/// <summary>
/// 选人界面点选祀时播一句选人语音（assets3d/voice/cn/select_1.wav / select_2.wav）。
/// 与 3D/语音模块同一条链路，受「战斗语音」开关控制。
/// </summary>
[HarmonyPatch(typeof(NCharacterSelectScreen), "SelectCharacter", new[] { typeof(NCharacterSelectButton) })]
internal static class SiSelectVoicePatch
{
    private static bool Prepare()
    {
        return AccessTools.Method(typeof(NCharacterSelectScreen), "SelectCharacter",
            new[] { typeof(NCharacterSelectButton) }) != null;
    }

    private static void Postfix(NCharacterSelectButton charSelectButton)
    {
        try
        {
            if (charSelectButton == null || charSelectButton.IsRandom)
            {
                return;
            }

            string? name = charSelectButton.Character?.GetType().Name;
            if (!string.Equals(name, "SiCharacter", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            VoiceService.OnCharacterSelected();
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][voice] select hook failed: " + e.Message);
        }
    }
}
