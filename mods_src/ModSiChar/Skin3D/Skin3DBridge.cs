using System;
using BaseLib.Config;
using Godot;
using SiChar.Config;

namespace SiChar.Skin3D;

/// <summary>
/// 把祀本体那份 BaseLib 配置（<see cref="SiCharConfig"/>）里的 3D/语音选项同步到运行期。
/// 不再单独注册配置页 —— 同一个 mod id 注册两次会覆盖掉原有条目（BGM 配置就是这么丢的）。
/// </summary>
internal static class Skin3DBridge
{
    private static bool _registered;

    internal static void Register(SkinConfig runtime)
    {
        if (_registered)
        {
            return;
        }

        try
        {
            ApplyToRuntime(runtime);

            ModConfig? config = ModConfigRegistry.Get("SiChar");
            if (config != null)
            {
                config.ConfigChanged += delegate { ApplyToRuntime(runtime); };
                config.OnConfigReloaded += delegate { ApplyToRuntime(runtime); };
            }
            else
            {
                GD.PushWarning("SiChar: SiCharConfig not found; 3D options stay at defaults.");
            }

            _registered = true;
        }
        catch (Exception e)
        {
            GD.PushWarning($"SiChar: 3D config bridge failed: {e.Message}");
        }
    }

    internal static void ApplyToRuntime(SkinConfig cfg)
    {
        cfg.Enable3D = SiCharConfig.Enable3D;
        cfg.Scale = SiCharConfig.AvatarScale;
        cfg.CameraPadding = SiCharConfig.CameraPadding;
        cfg.CameraLift = SiCharConfig.CameraLift;
        cfg.FacingYawDegrees = SiCharConfig.FacingYaw;
        cfg.Resolution = SiCharConfig.ViewportResolution;
        cfg.AlbedoScale = SiCharConfig.AlbedoScale;
        cfg.VoiceLanguage = SiCharConfig.VoiceLanguage.ToString();
        cfg.EnableVoice = SiCharConfig.EnableVoice;
        cfg.VoiceVolume = SiCharConfig.VoiceVolume;
        cfg.AttackVoiceChance = SiCharConfig.AttackVoiceChance;
        cfg.HurtVoiceChance = SiCharConfig.HurtVoiceChance;
        cfg.VoiceDebugLog = SiCharConfig.VoiceDebugLog;
        cfg.VoiceProtectMs = SiCharConfig.VoiceProtectMs;
        cfg.PoseTransition = SiCharConfig.EnablePoseTransition;
        cfg.AttackSegmentBlend = SiCharConfig.AttackSegmentBlend;
    }
}
