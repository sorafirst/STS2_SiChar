using System;
using BaseLib.Config;

namespace SiChar.Config;

public enum VoiceLanguageOption
{
    CN,
    JP,
    EN,
    KR,
}

/// <summary>
/// 祀的模组设置（BaseLib 的 SimpleModConfig：属性必须是 static，带 get/set 才会被列出来）。
/// 注册在 <see cref="ModInitializer.Initialize"/> 里，入口是「设置 → 模组配置 (BaseLib) → 祀」。
/// 配置文件落在 <c>%APPDATA%\SlayTheSpire2\mod_configs\SiChar.cfg</c>。
///
/// 只暴露两个玩家最需要的东西：
///   · BgmEnabled —— 是否播放祀的专属 BGM（关掉后不再接管战斗音乐，原版 BGM 照常）
///   · BgmVolume  —— 祀的 BGM 音量百分比（0-100，默认 100；最终音量 = 游戏「音乐」音量 × 本值 × 0.3）
/// </summary>
internal sealed class SiCharConfig : SimpleModConfig
{
    /// <summary>基础缩放：即使拉到 100%，也只占游戏「音乐」音量的三成，避免盖过原版。</summary>
    public const float BaseScale = 0.3f;

    [ConfigSection("BgmSection")]
    public static bool BgmEnabled { get; set; } = true;

    /// <summary>0-100 的百分比，滑块步进 5。</summary>
    [ConfigSlider(0, 100, 5)]
    public static int BgmVolume { get; set; } = 100;

    // ---------------- 3D 战斗立绘（由 Skin3DBridge 同步到运行期） ----------------

    [ConfigSection("AppearanceSection")]
    public static bool Enable3D { get; set; } = true;

    [ConfigSlider(0.5, 1.5, 0.05, Format = "{0:0.00}x")]
    public static float AvatarScale { get; set; } = 0.85f;

    [ConfigSlider(1.0, 3.5, 0.1, Format = "{0:0.0}x")]
    public static float CameraPadding { get; set; } = 2.6f;

    [ConfigSlider(-0.5, 2.5, 0.05, Format = "{0:0.00}")]
    public static float CameraLift { get; set; } = 1.0f;

    [ConfigSlider(0, 360, 5, Format = "{0:0}°")]
    public static int FacingYaw { get; set; } = 90;

    [ConfigSlider(256, 2048, 64, Format = "{0:0}px")]
    public static int ViewportResolution { get; set; } = 1536;

    [ConfigSlider(0.4, 1.2, 0.02, Format = "{0:0.00}")]
    public static float AlbedoScale { get; set; } = 0.82f;

    [ConfigSection("VoiceSection")]
    public static VoiceLanguageOption VoiceLanguage { get; set; } = VoiceLanguageOption.CN;

    public static bool EnableVoice { get; set; } = true;

    [ConfigSlider(0.0, 2.0, 0.05, Format = "{0:P0}")]
    [ConfigVisibleIf("EnableVoice")]
    public static float VoiceVolume { get; set; } = 0.7f;

    [ConfigSlider(0.0, 1.0, 0.05, Format = "{0:P0}")]
    [ConfigVisibleIf("EnableVoice")]
    public static float AttackVoiceChance { get; set; } = 0.7f;

    [ConfigSlider(0.0, 1.0, 0.05, Format = "{0:P0}")]
    [ConfigVisibleIf("EnableVoice")]
    public static float HurtVoiceChance { get; set; } = 0.6f;

    [ConfigVisibleIf("EnableVoice")]
    public static bool VoiceDebugLog { get; set; } = true;

    [ConfigSlider(0, 2000, 50, Format = "{0:0}ms")]
    [ConfigVisibleIf("EnableVoice")]
    public static int VoiceProtectMs { get; set; } = 700;

    [ConfigSection("CombatSection")]
    public static bool EnablePoseTransition { get; set; } = true;

    [ConfigSlider(0.0, 0.5, 0.01, Format = "{0:0.00}s")]
    public static float AttackSegmentBlend { get; set; } = 0.08f;

    /// <summary>换算成 0-1 的音量系数（给 SiMusicController 用；get-only 属性不会被当成设置项）。</summary>
    public static float VolumeFactor =>
        BgmEnabled ? Math.Clamp(BgmVolume, 0, 100) / 100f * BaseScale : 0f;
}
