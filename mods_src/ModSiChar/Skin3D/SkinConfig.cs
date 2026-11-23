using System;
using System.IO;
using System.Text.Json;

namespace SiChar.Skin3D;

/// <summary>
/// 本机配置（mod 目录下的 <c>config.json</c>，改完重启游戏生效）。
/// 刻意做得极简：先能跑起来，再谈界面。
/// </summary>
internal sealed class SkinConfig
{
    /// <summary>是否启用 3D 立绘（关掉 = 保留原版 Spine 立绘）。</summary>
    public bool Enable3D { get; set; } = true;

    /// <summary>
    /// 要替换的角色类名（entity.Player.Character.GetType().Name）。
    /// 默认必须是 SiCharacter —— 工坊副本没有 config.json，以前默认值是 "Fool"，
    /// 结果工坊玩家 3D 初始化成功但只对 Fool 生效，祀一直是 2D。
    /// </summary>
    public string TargetCharacter { get; set; } = "SiCharacter";

    /// <summary>离屏 SubViewport 边长（像素）。越高越清晰，越吃性能。</summary>
    public int Resolution { get; set; } = 1536;

    /// <summary>取景框宽高比：1.0 = 正方形；1.6~2.0 = 横向更宽，动作幅度大也不会出画。</summary>
    public float ViewportAspect { get; set; } = 2.0f;

    /// <summary>是否直接隐藏没有贴图的 fx 部件（翅膀/纱/飘带），默认 true。</summary>
    public bool HideFxParts { get; set; } = true;

    /// <summary>动作之间的交叉淡入时长（秒）。0 = 硬切。</summary>
    public float BlendSeconds { get; set; } = 0.2f;

    /// <summary>是否用「当前姿势快照」做过渡（消除切换时的点跳）。</summary>
    public bool PoseTransition { get; set; } = true;

    /// <summary>连击窗口（秒）：距上次攻击牌不超过这个时间就推进到下一段。</summary>
    public float AttackComboWindow { get; set; } = 1.2f;

    /// <summary>连段之间的交叉时长（比回待机短，连击要利落）。</summary>
    public float AttackSegmentBlend { get; set; } = 0.08f;

    /// <summary>兜底：如果没有出牌事件（hook 失效），用 Attack trigger 驱动单段攻击。</summary>
    public bool AttackFromTrigger { get; set; } = false;

    /// <summary>是否播放攻击语音。</summary>
    public bool EnableVoice { get; set; } = true;

    /// <summary>语音音量（线性，1.0 = 原音量）。</summary>
    public float VoiceVolume { get; set; } = 0.7f;

    /// <summary>攻击语音触发概率（0~1）。</summary>
    public float AttackVoiceChance { get; set; } = 0.7f;

    /// <summary>受击语音触发概率（0~1）。</summary>
    public float HurtVoiceChance { get; set; } = 0.6f;

    /// <summary>语音语种：CN / JP / EN / KR（对应 assets3d/voice/&lt;lang&gt;）。</summary>
    public string VoiceLanguage { get; set; } = "CN";

    /// <summary>是否把每次语音激活的详情打到日志（来源/池/实际文件）。</summary>
    public bool VoiceDebugLog { get; set; } = true;

    /// <summary>攻击语音刚播放的这段时间内，受击/施法语音不打断它（毫秒）。</summary>
    public int VoiceProtectMs { get; set; } = 700;

    /// <summary>相机取景余量：1.2 = 身高再留 20%，动作幅度大时调到 1.5~1.8。</summary>
    public float CameraPadding { get; set; } = 2.6f;

    /// <summary>相机中心上移量（世界单位）：给跳跃动作留头部空间，脚仍然贴地。</summary>
    public float CameraLift { get; set; } = 1.0f;

    /// <summary>相机是否横向跟随髋骨（默认 true，角色不会走出取景框）。</summary>
    public bool FollowMotion { get; set; } = true;

    /// <summary>是否给立绘加一圈描边（更像尖塔的 2D 手绘）。</summary>
    public bool Outline { get; set; } = true;

    /// <summary>2D 侧色阶压缩（posterize）。0/1 = 关闭；6~10 = 明显的赛璐璐分色。</summary>
    public int PosterizeLevels { get; set; } = 0;

    /// <summary>
    /// 模型朝向（度）。glb 正面通常朝 +Z（相机），而战斗里玩家在左侧要朝右（+X），所以 90 是常用值；
    /// 0 = 面向镜头，180 = 背对，-90 = 朝左。
    /// </summary>
    public float FacingYawDegrees { get; set; } = 90f;

    /// <summary>整体缩放微调。</summary>
    public float Scale { get; set; } = 0.85f;

    /// <summary>整体上下偏移（原版坐标像素）。</summary>
    public float VerticalOffset { get; set; } = 0f;

    /// <summary>是否把原版 Spine 立绘变透明（关掉可用来对位调试）。</summary>
    public bool HideVanillaBody { get; set; } = true;

    // ---- 渲染 / 曝光 ----

    /// <summary>环境光强度。觉得整体发亮、发灰就先降这个（0.25~0.6）。</summary>
    public float AmbientEnergy { get; set; } = 0.45f;

    /// <summary>主方向光强度。</summary>
    public float KeyLightEnergy { get; set; } = 1.0f;

    /// <summary>补光强度。</summary>
    public float FillLightEnergy { get; set; } = 0.35f;

    /// <summary>曝光倍率（1.0 = 不调，0.9 压暗一档）。</summary>
    public float Exposure { get; set; } = 0.95f;

    /// <summary>亮度（1.0 = 原样）。</summary>
    public float Brightness { get; set; } = 0.98f;

    /// <summary>对比度（1.0 = 原样，1.05~1.15 会更“实”）。</summary>
    public float Contrast { get; set; } = 1.08f;

    /// <summary>饱和度（1.0 = 原样）。</summary>
    public float Saturation { get; set; } = 1.05f;

    // ---- 3 渲 2 ----

    /// <summary>是否用 unshaded 三档假明暗（参考 TyphlosFoolSkin，没有高光，不会过曝）。</summary>
    public bool Stylized { get; set; } = true;

    /// <summary>暗部亮度（0.85 更暗、0.95 更平）。</summary>
    public float StylizedShadeLow { get; set; } = 0.89f;

    /// <summary>菲涅尔边缘光强度。</summary>
    public float StylizedRim { get; set; } = 0.10f;

    /// <summary>是否用「3 渲 2」卡通着色（硬边两档明暗 + 边缘光）替代 PBR。</summary>
    public bool Toon { get; set; } = false;

    /// <summary>明暗分界（0~1，越大阴影越多）。</summary>
    public float ToonShadowThreshold { get; set; } = 0.34f;

    /// <summary>边缘光强度（0~1）。</summary>
    public float ToonRim { get; set; } = 0.32f;

    // ---- PBR 材质微调（Toon=false 时生效） ----

    /// <summary>粗糙度：调高能压掉塑料感高光（0.6~1.0）。</summary>
    public float PbrRoughness { get; set; } = 0.9f;

    /// <summary>高光强度：调低能避免脸部/衣服泛白（0.0~0.5）。</summary>
    public float PbrSpecular { get; set; } = 0.15f;

    /// <summary>金属度：二次元角色一般 0。</summary>
    public float PbrMetallic { get; set; } = 0f;

    /// <summary>贴图整体压暗系数（1.0 = 原样）。白色衣服/皮肤过曝时先降这个。</summary>
    public float AlbedoScale { get; set; } = 0.82f;

    /// <summary>
    /// 纯平面模式：unshaded 直接输出贴图，完全不算法线/光照。
    /// 这是唯一「不会在身上出色块」的平面化手段（因为不用法线）。
    /// </summary>
    public bool Flat { get; set; } = false;

    /// <summary>
    /// 原厂 ramp 模式：用游戏自带的 256x1 渐变贴图（_RD）做明暗，而不是引擎光照。
    /// 过渡曲线来自美术画的贴图，所以不会有色块。
    /// </summary>
    public bool Ramp { get; set; } = true;

    /// <summary>ramp 采样偏移：+0.1 = 整体更亮，-0.1 = 阴影更重。</summary>
    public float RampShift { get; set; } = 0f;

    internal static SkinConfig Load(string modDirectory)
    {
        try
        {
            string path = Path.Combine(modDirectory, "config.json");
            if (!File.Exists(path))
            {
                return new SkinConfig();
            }

            SkinConfig? cfg = JsonSerializer.Deserialize<SkinConfig>(
                File.ReadAllText(path),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (cfg == null)
            {
                return new SkinConfig();
            }

            cfg.Resolution = Math.Clamp(cfg.Resolution, 256, 2048);
            return cfg;
        }
        catch (Exception e)
        {
            Godot.GD.PushWarning($"Skin3DLab: config.json 读取失败，用默认值（{e.Message}）。");
            return new SkinConfig();
        }
    }
}
