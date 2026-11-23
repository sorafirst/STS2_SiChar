using System;
using System.Collections.Generic;
using System.IO;
using Godot;

namespace SiChar.Skin3D;

/// <summary>
/// 一个角色实例的全部 3D 呈现：SubViewport + 正交相机 + 用贴图铺出来的 Sprite2D。
/// 节点树：
/// <code>
/// NCreatureVisuals
/// └── Skin3DLabOverlay (Node2D)      ← 本类
///     ├── SubViewport                ← 透明背景，独立 3D 世界
///     │   ├── model.glb 实例
///     │   ├── Camera3D (正交)
///     │   ├── DirectionalLight3D
///     │   └── WorldEnvironment
///     └── Sprite2D                   ← Texture = SubViewport.GetTexture()
/// </code>
///
/// 注意：项目是 Microsoft.NET.Sdk（没有 Godot 源生成器），
/// 所以**不要**覆写 _Process/_Ready 去等回调，改用内置节点 + 信号驱动。
/// </summary>
internal sealed class SkinOverlay : Node2D
{
    private static readonly Dictionary<string, string> TriggerToClip = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Idle"] = "idle",
        ["Revive"] = "idle",
        ["Relaxed"] = "idle",
        ["Hit"] = "hurt",
        ["Dead"] = "die",
    };

    private static readonly string[] ClipKeys = { "idle", "attack_1", "attack_2", "attack_3", "attack_4", "attack_5", "heavy", "hurt", "die" };

    private static readonly string[] AttackOrder = { "attack_1", "attack_2", "attack_3", "attack_4", "attack_5" };

    private readonly Dictionary<string, Animation> _clips = new Dictionary<string, Animation>(StringComparer.OrdinalIgnoreCase);

    private SubViewport? _viewport;
    private Sprite2D? _image;
    private Node3D? _actor;
    private Skeleton3D? _skeleton;
    private AnimationPlayer? _player;
    private Camera3D? _camera;
    private int _followBone = -1;
    private float _camCenterY;
    private float _camZ;
    private SceneTree? _tree;

    private Node2D? _vanillaBody;
    private bool _mirrored;
    private string _current = "";
    private int _attackIndex;
    private double _lastAttackAt = -999.0;
    private AudioStreamPlayer? _voice;
    private readonly Dictionary<string, List<AudioStream>> _voices = new Dictionary<string, List<AudioStream>>(StringComparer.OrdinalIgnoreCase);
    private float _resX = 1024f;
    private float _resY = 1024f;
    private float _groundPixel;
    private float _imageScale = 1f;
    private Rect2 _bounds;

    internal void Build(Rect2 bounds)
    {
        _bounds = bounds;
        SkinConfig config = MainFile.Config;

        int resolution = Mathf.Clamp(config.Resolution, 256, 2048);
        float aspect = Mathf.Clamp(config.ViewportAspect, 1f, 3f);
        _resY = resolution;
        _resX = Mathf.Max(64f, Mathf.Round(resolution * aspect));

        Node3D? actor = SkinLibrary.ImportModel();
        if (actor == null)
        {
            QueueFree();
            return;
        }

        _actor = actor;
        actor.Name = "Skin3DLabActor";
        actor.RotationDegrees = new Vector3(0f, config.FacingYawDegrees, 0f);

        SubViewport viewport = new SubViewport
        {
            Name = "Skin3DLabViewport",
            Size = new Vector2I((int)_resX, (int)_resY),
            TransparentBg = true,
            OwnWorld3D = true,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
            Msaa3D = Viewport.Msaa.Msaa4X,
        };

        AddChild(viewport);
        viewport.AddChild(actor);
        _viewport = viewport;

        FixMaterials(actor);

        List<Skeleton3D> skeletons = SkinLibrary.FindSkeletons(actor);
        _skeleton = skeletons.Count > 0 ? skeletons[0] : null;

        AnimationPlayer? player = actor.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
        if (player == null)
        {
            player = new AnimationPlayer { Name = "Skin3DLabPlayer", RootNode = new NodePath("..") };
            actor.AddChild(player);
        }

        _player = player;
        if (player.GetAnimationLibrary("") == null)
        {
            player.AddAnimationLibrary("", new AnimationLibrary());
        }

        _library = player.GetAnimationLibrary("");

        // 动作片段是一次性的，播完必须自己回待机；游戏并不会在每次动作后都补一个 Idle。
        player.AnimationFinished += OnAnimationFinished;

        BuildEnvironment(viewport);
        RegisterClips(actor, player);
        int bones = _skeleton?.GetBoneCount() ?? 0;
        GD.Print($"Skin3DLab: model ready, skeletons={skeletons.Count}, bones={bones}, clips={_clips.Count}, yaw={config.FacingYawDegrees}");

        BuildCamera(actor);
        BuildSprite();

        PlayTrigger("Idle");
        ConnectFrame();
    }

    private void ConnectFrame()
    {
        _tree = GetTree();
        if (_tree != null)
        {
            _tree.ProcessFrame += OnFrame;
        }

        TreeExiting += OnTreeExiting;
    }

    private void OnTreeExiting()
    {
        if (_tree != null)
        {
            _tree.ProcessFrame -= OnFrame;
            _tree = null;
        }
    }

    /// <summary>
    /// 相机横向跟随髋骨：不管动作把角色推多远，人物始终留在取景框中央，
    /// 从根上消除「走出固定区域就被裁掉」的问题。
    /// </summary>
    /// <summary>绑定原版立绘节点：它被翻转（Surrounded / 帝王蟹转向）时，3D 立绘跟着镜像。</summary>
    internal void BindBody(Node2D body)
    {
        _vanillaBody = body;
    }

    private void OnFrame()
    {
        // 原版通过把 Body 的 Scale.X 取反来表示「转身」，overlay 不是它的子节点，得手动跟。
        if (_vanillaBody != null && GodotObject.IsInstanceValid(_vanillaBody) && _image != null)
        {
            bool mirrored = _vanillaBody.Scale.X < 0f;
            if (mirrored != _mirrored)
            {
                _mirrored = mirrored;
                _image.FlipH = mirrored;
                GD.Print($"SiChar: facing mirrored={mirrored}");
            }
        }

        if (!MainFile.Config.FollowMotion || _camera == null || _skeleton == null || _followBone < 0)
        {
            return;
        }

        Vector3 pelvis = (_skeleton.GlobalTransform * _skeleton.GetBoneGlobalPose(_followBone)).Origin;
        _camera.Position = new Vector3(pelvis.X, _camCenterY, _camZ);
        if (_camera.IsInsideTree())
        {
            _camera.LookAt(new Vector3(pelvis.X, _camCenterY, 0f), Vector3.Up);
        }
    }

    private void BuildEnvironment(SubViewport viewport)
    {
        SkinConfig config = MainFile.Config;

        // 背景交给 SubViewport.TransparentBg；这里控制整体曝光与色彩。
        Godot.Environment environment = new Godot.Environment
        {
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = new Color(0.52f, 0.56f, 0.66f),
            AmbientLightEnergy = config.AmbientEnergy,
            TonemapMode = Godot.Environment.ToneMapper.Filmic,
            TonemapExposure = config.Exposure,
            AdjustmentEnabled = true,
            AdjustmentBrightness = config.Brightness,
            AdjustmentContrast = config.Contrast,
            AdjustmentSaturation = config.Saturation,
        };

        viewport.AddChild(new WorldEnvironment { Environment = environment });

        viewport.AddChild(new DirectionalLight3D
        {
            RotationDegrees = new Vector3(-42f, -28f, 0f),
            LightEnergy = config.KeyLightEnergy,
            ShadowEnabled = false,
        });

        viewport.AddChild(new OmniLight3D
        {
            Position = new Vector3(-2f, 2f, 2.5f),
            LightEnergy = config.FillLightEnergy,
            OmniRange = 8f,
        });
    }

    private void RegisterClips(Node3D actor, AnimationPlayer player)
    {
        AnimationLibrary? library = player.GetAnimationLibrary("");
        if (library == null)
        {
            return;
        }

        foreach (string key in ClipKeys)
        {
            Animation? clip = SkinLibrary.ResolveClip(key, actor, player);
            if (clip == null)
            {
                GD.PushWarning($"Skin3DLab: clip '{key}' not found.");
                continue;
            }

            clip.LoopMode = key == "idle" ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;
            library.AddAnimation(key, clip);
            _clips[key] = clip;
        }
    }

    private void BuildCamera(Node3D actor)
    {
        if (_viewport == null)
        {
            return;
        }

        Vector3 min = Vector3.Zero;
        Vector3 max = Vector3.Zero;
        Vector3 center = Vector3.Zero;
        float height = 0f;

        bool measured = _skeleton != null && TryMeasureSkeleton(_skeleton, out min, out max, out center, out height);
        if (!measured)
        {
            measured = TryMeasureMeshes(actor, out min, out max, out center, out height);
        }

        if (!measured || height <= 0.0001f)
        {
            GD.PushWarning("Skin3DLab: 无法测量模型尺寸，使用默认取景。");
            min = new Vector3(-0.5f, 0f, -0.5f);
            max = new Vector3(0.5f, 1.8f, 0.5f);
            center = new Vector3(0f, 0.9f, 0f);
            height = 1.8f;
        }

        float orthoSize = height * Mathf.Max(1.02f, MainFile.Config.CameraPadding);

        Camera3D camera = new Camera3D
        {
            Name = "Skin3DLabCamera",
            Projection = Camera3D.ProjectionType.Orthogonal,
            Size = orthoSize,
            Current = true,
        };

        // 正交相机放到包围盒中心正前方，视线穿过模型中心。
        // CameraLift 把中心整体抬高：跳跃动作（attack_4 根骨最高 1.88）不会被顶部切掉，脚也还在画面里。
        float distance = Mathf.Max(max.Z - min.Z, 1f) * 3f + Mathf.Max(height, 1f);
        float camY = center.Y + MainFile.Config.CameraLift;
        camera.Position = new Vector3(center.X, camY, max.Z + distance);
        camera.LookAt(new Vector3(center.X, camY, center.Z), Vector3.Up);
        _viewport.AddChild(camera);
        _camera = camera;
        _camCenterY = camY;
        _camZ = camera.Position.Z;
        _followBone = _skeleton?.FindBone("Bip001") ?? -1;

        // 脚底（包围盒底边）在视口里所在的那一行像素。视口变宽不影响纵向映射。
        float bottomRow = (0.5f + (_camCenterY - min.Y) / orthoSize) * _resY;
        _groundPixel = Mathf.Clamp(bottomRow, _resY * 0.5f, _resY * 0.999f);

        // 让渲染出来的角色高度正好等于原版 Bounds 的高度。
        _imageScale = _bounds.Size.Y * orthoSize / (Mathf.Max(height, 0.01f) * _resY) * MainFile.Config.Scale;

        GD.Print($"Skin3DLab: fit bounds={_bounds.Size} viewport={_resX:F0}x{_resY:F0} modelHeight={height:F3} " +
                 $"ortho={orthoSize:F2} scale={_imageScale:F3} groundPixel={_groundPixel:F0}");
    }

    private void BuildSprite()
    {
        if (_viewport == null)
        {
            return;
        }

        SkinConfig config = MainFile.Config;
        ShaderMaterial? spriteMaterial = null;
        if (config.Outline || config.PosterizeLevels > 1)
        {
            spriteMaterial = OutlineMaterial();
            spriteMaterial.SetShaderParameter("levels", (float)config.PosterizeLevels);
        }

        Sprite2D image = new Sprite2D
        {
            Name = "Skin3DLabImage",
            Texture = _viewport.GetTexture(),
            Centered = false,
            Offset = new Vector2(-_resX * 0.5f, -_groundPixel),
            Scale = Vector2.One * _imageScale,
            Material = spriteMaterial,
        };

        AddChild(image);
        _image = image;

        // 脚底对齐 Bounds 的底边中点。
        Position = new Vector2(
            _bounds.GetCenter().X,
            _bounds.End.Y + MainFile.Config.VerticalOffset);
    }

    /// <summary>由 NCreature.StartDeathAnim 直接调用：不依赖 trigger，保证一定会播死亡动作。</summary>
    internal void PlayDeath()
    {
        if (_player == null || !_clips.ContainsKey("die"))
        {
            GD.PushWarning("SiChar: die clip unavailable");
            return;
        }

        _current = "die";
        _player.Play("die", 0.0);
        GD.Print("SiChar: death anim started (StartDeathAnim)");
    }

    internal void PlayTrigger(string trigger)
    {
        if (_player == null || _clips.Count == 0)
        {
            return;
        }

        // 攻击牌：由出牌事件驱动（见 MainFile 里的 CardModel.OnPlayWrapper 补丁）。
        if (string.Equals(trigger, "Attack", StringComparison.OrdinalIgnoreCase))
        {
            if (MainFile.Config.AttackFromTrigger)
            {
                PlayAttackCard(false, 0);
            }

            return;
        }

        if (!TriggerToClip.TryGetValue(trigger, out string? key) || !_clips.ContainsKey(key))
        {
            if (!_clips.ContainsKey("idle"))
            {
                return;
            }

            key = "idle";
        }

        bool actionPlaying = _player.IsPlaying() && _current.Length > 0 && _current != "idle" && _current != "die";

        // 一次性动作正在播时，不要被 Idle 请求提前打断（受伤/攻击要有完整收招）。
        if (key == "idle" && actionPlaying)
        {
            return;
        }

        if (string.Equals(_current, key, StringComparison.Ordinal) && (key == "idle" || _player.IsPlaying()))
        {
            return;
        }

        // 死亡要立刻打断当前动作（攻击/受击都可能还在播），所以 die 不走混合。
        PlayClip(key, key == "die" ? 0.0 : Math.Max(0f, MainFile.Config.BlendSeconds), 0.0);
    }

    /// <summary>
    /// 连击计数：距上次出招 ≤ AttackComboWindow 视为连段，索引 +1（封顶到第 4 段）；
    /// 超时则从第 1 段重新开始。每次只播这一段的前 1.5~1.8 秒（见 AttackWindows）。
    /// </summary>
    /// <summary>把 mod 目录 assets3d/voice 下的语音按文件名前缀分组（attack_1_2.wav → attack_1）。</summary>
    private void LoadAttackVoices()
    {
        try
        {
            string dir = Path.Combine(MainFile.ModDirectory, "assets3d", "voice");
            if (!Directory.Exists(dir))
            {
                return;
            }

            foreach (string file in Directory.GetFiles(dir, "*.wav"))
            {
                string stem = Path.GetFileNameWithoutExtension(file);
                int cut = stem.LastIndexOf('_');
                if (cut <= 0)
                {
                    continue;
                }

                string key = stem.Substring(0, cut);
                AudioStreamWav? stream = AudioStreamWav.LoadFromFile(file);
                if (stream == null)
                {
                    continue;
                }

                if (!_voices.TryGetValue(key, out List<AudioStream>? list))
                {
                    list = new List<AudioStream>();
                    _voices[key] = list;
                }

                list.Add(stream);
            }

            GD.Print($"SiChar3D: voices loaded keys=[{string.Join(",", _voices.Keys)}]");
        }
        catch (Exception e)
        {
            GD.PushWarning($"SiChar3D: voice load failed: {e.Message}");
        }
    }

    private static float VoiceGain(string key)
    {
        if (key == "heavy")
        {
            return 0.9f;
        }

        if (key == "hurt")
        {
            return 0.55f;
        }

        return 0.7f;
    }

    /// <summary>
    /// 出攻击牌时调用（一次出牌 = 一次调用，多段攻击牌也只调用一次）。
    /// 规则：
    ///  - 当前没有攻击在播 → 播第 1 段，并一直播到片段结束；
    ///  - 攻击还在播、又出了一张牌 → 群攻播「重击」，否则推进到下一段普通攻击（2/3/4 封顶）。
    /// </summary>
    internal void PlayAttackCard(bool aoe, int voiceTier)
    {
        if (_player == null || !_clips.ContainsKey("attack_1"))
        {
            return;
        }

        bool attacking = _player.IsPlaying() && _current.StartsWith("attack", StringComparison.Ordinal);
        bool heavyAnim = aoe;
        double blend = Math.Max(0f, MainFile.Config.AttackSegmentBlend);

        int next = attacking ? Math.Min(_attackIndex + 1, AttackOrder.Length - 1) : 0;

        _attackIndex = next;

        if (attacking && heavyAnim)
        {
            PlayClip("heavy", blend, 0.0);
            GD.Print($"SiChar: attack card -> heavy (aoe={aoe})");
            return;
        }

        PlayClip(attacking ? AttackOrder[next] : "attack_1", blend, 0.0);
        GD.Print($"SiChar: attack card -> {(attacking ? AttackOrder[next] : "attack_1")} (tier={voiceTier} aoe={aoe})");
    }

    private void PlayClip(string key, double blend, double seekTo)
    {
        if (_player == null)
        {
            return;
        }

        _current = key;
        _player.SpeedScale = 1f;

        // 硬切会「点跳」：先把当前姿势抓成单帧快照，再从快照交叉到目标。
        if (MainFile.Config.PoseTransition && _hasPlayed && blend > 0.0 && _skeleton != null && _library != null)
        {
            PlayPoseSnapshot();
        }

        _player.Play(key, blend);
        if (seekTo > 0.0)
        {
            _player.Seek(seekTo, true);
        }

        _hasPlayed = true;
    }

    private AnimationLibrary? _library;
    private bool _hasPlayed;

    /// <summary>把当前骨架姿势烘成一张 0.5 秒的静止动画，作为交叉淡入的起点。</summary>
    private void PlayPoseSnapshot()
    {
        if (_skeleton == null || _library == null || _actor == null || _player == null)
        {
            return;
        }

        string skeletonPath = _actor.GetPathTo(_skeleton).ToString();
        Animation snapshot = new Animation { Length = 0.5f, LoopMode = Animation.LoopModeEnum.None };

        int count = _skeleton.GetBoneCount();
        for (int i = 0; i < count; i++)
        {
            string bone = _skeleton.GetBoneName(i).ToString();
            string path = skeletonPath + ":" + bone;

            Vector3 position = _skeleton.GetBonePosePosition(i);
            Quaternion rotation = _skeleton.GetBonePoseRotation(i);
            Vector3 scale = _skeleton.GetBonePoseScale(i);

            int t = snapshot.AddTrack(Animation.TrackType.Position3D);
            snapshot.TrackSetPath(t, path);
            snapshot.TrackInsertKey(t, 0.0, position);
            snapshot.TrackInsertKey(t, 0.5, position);

            t = snapshot.AddTrack(Animation.TrackType.Rotation3D);
            snapshot.TrackSetPath(t, path);
            snapshot.TrackInsertKey(t, 0.0, rotation);
            snapshot.TrackInsertKey(t, 0.5, rotation);

            t = snapshot.AddTrack(Animation.TrackType.Scale3D);
            snapshot.TrackSetPath(t, path);
            snapshot.TrackInsertKey(t, 0.0, scale);
            snapshot.TrackInsertKey(t, 0.5, scale);
        }

        if (_library.HasAnimation("__pose"))
        {
            _library.RemoveAnimation("__pose");
        }

        _library.AddAnimation("__pose", snapshot);
        _player.Play("__pose", 0.0);
        _player.Seek(0.0, true);
    }

    /// <summary>
    /// 源资产的材质没为「实时渲染」准备：
    ///  - <c>*_depthonly</c> / <c>shadow_common</c> / <c>objectline</c> 是给阴影/描边 pass 用的代理网格，
    ///    直接画出来就是黑色块（翅膀、披风最容易中招）→ 换成 discard 材质；
    ///  - 贴图带 alpha 但材质没声明透明 → 开 alpha scissor，否则透贴区域是黑边；
    ///  - 统一开各向异性过滤 + 关投影，避免近看糊、边缘脏。
    /// </summary>
    private static void FixMaterials(Node3D root)
    {
        Shader discardShader = new Shader { Code = "shader_type spatial; void fragment(){ discard; }" };
        ShaderMaterial discard = new ShaderMaterial { Shader = discardShader };
        int hidden = 0;
        int clipped = 0;
        int fx = 0;
        int toon = 0;

        foreach (MeshInstance3D mesh in FindMeshes(root))
        {
            mesh.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
            Mesh? resource = mesh.Mesh;
            if (resource == null)
            {
                continue;
            }

            for (int surface = 0; surface < resource.GetSurfaceCount(); surface++)
            {
                if (mesh.GetActiveMaterial(surface) is not BaseMaterial3D source)
                {
                    continue;
                }

                string name = source.ResourceName ?? "";
                if (name.Contains("depthonly", StringComparison.OrdinalIgnoreCase)
                    || name.Contains("shadow_common", StringComparison.OrdinalIgnoreCase)
                    || name.Contains("objectline", StringComparison.OrdinalIgnoreCase))
                {
                    mesh.SetSurfaceOverrideMaterial(surface, discard);
                    hidden++;
                    continue;
                }

                BaseMaterial3D material = (BaseMaterial3D)source.Duplicate();
                material.ResourceName = name;
                material.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;

                // 压掉 PBR 的塑料高光，颜色才不会被白高光冲淡。
                SkinConfig cfg = MainFile.Config;
                material.Roughness = cfg.PbrRoughness;
                material.Metallic = cfg.PbrMetallic;
                material.MetallicSpecular = cfg.PbrSpecular;
                float scale = Mathf.Clamp(cfg.AlbedoScale, 0.2f, 1.5f);
                Color tint = material.AlbedoColor;
                material.AlbedoColor = new Color(tint.R * scale, tint.G * scale, tint.B * scale, tint.A);

                // 源游戏的 fx 材质（翅膀/披风/光效）没有 baseColor 贴图，godot 会用默认白模渲染。
                // 默认直接丢掉；想看看它们原本多大可以把 HideFxParts 设成 false（会换成半透明材质）。
                if (material.AlbedoTexture == null)
                {
                    if (MainFile.Config.HideFxParts)
                    {
                        mesh.SetSurfaceOverrideMaterial(surface, discard);
                        hidden++;
                    }
                    else
                    {
                        mesh.SetSurfaceOverrideMaterial(surface, FxMaterial());
                        fx++;
                    }

                    continue;
                }

                Texture2D? albedo = material.AlbedoTexture;

                // 只信 glTF 声明的 alphaMode，不要用「贴图有 alpha 通道」来判断：
                // 这套资产的 baseColor 普遍带 alpha 通道，但那多半是遮罩/权重，
                // 当裁剪用会在衣服上打出一堆洞（之前的一堆黑色斑块就是这么来的）。
                bool declaredBlend = source.Transparency == BaseMaterial3D.TransparencyEnum.Alpha;
                bool hasAlpha = declaredBlend;

                if (MainFile.Config.Ramp && !declaredBlend)
                {
                    Texture2D? ramp = RampTexture(name);
                    if (ramp != null)
                    {
                        mesh.SetSurfaceOverrideMaterial(surface, MakeRampMaterial(
                            albedo!,
                            material.AlbedoColor,
                            hasAlpha && !name.Contains("_fx_", StringComparison.OrdinalIgnoreCase),
                            ramp,
                            source.CullMode == BaseMaterial3D.CullModeEnum.Disabled));
                        toon++;
                        continue;
                    }
                }

                if (MainFile.Config.Flat)
                {
                    mesh.SetSurfaceOverrideMaterial(surface, MakeFlatMaterial(albedo!, material.AlbedoColor, hasAlpha && !name.Contains("_fx_", StringComparison.OrdinalIgnoreCase)));
                    toon++;
                    continue;
                }

                if (MainFile.Config.Stylized)
                {
                    mesh.SetSurfaceOverrideMaterial(surface, MakeStylizedMaterial(albedo!, material.AlbedoColor, hasAlpha && !name.Contains("_fx_", StringComparison.OrdinalIgnoreCase)));
                    toon++;
                    continue;
                }

                if (MainFile.Config.Toon)
                {
                    mesh.SetSurfaceOverrideMaterial(surface, MakeToonMaterial(albedo!, material.AlbedoColor, hasAlpha && !name.Contains("_fx_", StringComparison.OrdinalIgnoreCase)));
                    toon++;
                    continue;
                }
                if (hasAlpha)
                {
                    // fx 网格通常是半透明能量体：用混合；其余用 alpha 裁剪。
                    if (name.Contains("_fx_", StringComparison.OrdinalIgnoreCase))
                    {
                        material.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
                        material.BlendMode = BaseMaterial3D.BlendModeEnum.Mix;
                        material.CullMode = BaseMaterial3D.CullModeEnum.Disabled;
                    }
                    else
                    {
                        material.Transparency = BaseMaterial3D.TransparencyEnum.AlphaScissor;
                        material.AlphaScissorThreshold = 0.35f;
                    }

                    clipped++;
                }

                mesh.SetSurfaceOverrideMaterial(surface, material);
            }
        }

        GD.Print($"Skin3DLab: materials fixed, proxy-hidden={hidden}, toon={toon}, alpha-cutout={clipped}, fx-liquid={fx}");
        DumpMeshes(root);
    }

    /// <summary>
    /// 3 渲 2：自带 light() 的硬边着色器 —— 漫反射只分亮/暗两档 + 边缘光，
    /// 不走 PBR 的连续高光，看起来才是「3D 模型的手绘 2D 立绘」。
    /// </summary>
    private static Shader? _toonShader;

    private static Shader ToonShader()
    {
        if (_toonShader != null)
        {
            return _toonShader;
        }

        _toonShader = new Shader
        {
            Code = @"shader_type spatial;
render_mode cull_disabled, depth_draw_opaque, specular_disabled, shadows_disabled;

uniform sampler2D albedo_tex : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
uniform vec4 albedo_color : source_color = vec4(1.0);
uniform float alpha_cut = 0.0;
uniform float shadow_threshold = 0.34;
uniform float band_softness = 0.035;
uniform float shadow_floor = 0.46;
uniform float rim_strength = 0.32;
uniform vec4 rim_color : source_color = vec4(0.72, 0.84, 1.0, 1.0);

void fragment() {
    vec4 c = texture(albedo_tex, UV) * albedo_color;
    if (alpha_cut > 0.0 && c.a < alpha_cut) { discard; }
    ALBEDO = c.rgb;
    ALPHA = c.a;
    ROUGHNESS = 1.0;
    SPECULAR = 0.0;
    METALLIC = 0.0;
}

void light() {
    float ndl = dot(normalize(NORMAL), normalize(LIGHT));
    // 用屏幕导数把明暗分界做 1px 抗锯齿，否则硬边会在斜面上抖成一格一格的色块。
    float aa = max(fwidth(ndl) * 1.2, 0.004);
    float lit = smoothstep(shadow_threshold - aa, shadow_threshold + aa, ndl);
    float shade = mix(shadow_floor, 1.0, lit);
    DIFFUSE_LIGHT += LIGHT_COLOR * ATTENUATION * shade * ALBEDO / PI;

    float rim = pow(1.0 - clamp(dot(normalize(NORMAL), normalize(VIEW)), 0.0, 1.0), 3.0);
    DIFFUSE_LIGHT += rim_color.rgb * rim * rim_strength * lit * LIGHT_COLOR * ATTENUATION;
}",
        };

        return _toonShader;
    }

    private static ShaderMaterial MakeToonMaterial(Texture2D albedo, Color tint, bool cutout)
    {
        SkinConfig config = MainFile.Config;
        ShaderMaterial material = new ShaderMaterial { Shader = ToonShader() };
        material.SetShaderParameter("albedo_tex", albedo);
        material.SetShaderParameter("albedo_color", tint);
        material.SetShaderParameter("alpha_cut", cutout ? 0.35f : 0.0f);
        material.SetShaderParameter("shadow_threshold", config.ToonShadowThreshold);
        material.SetShaderParameter("rim_strength", config.ToonRim);
        return material;
    }

    /// <summary>
    /// 参考 TyphlosFoolSkin 的做法：<c>render_mode unshaded</c>，完全不用灯光/高光，
    /// 明暗是拿世界法线对着一个固定光向做三档硬切（1.04 / 0.97 / 0.89），再加菲涅尔边缘光。
    /// 因为没有任何 specular，白衣/白毛不会过曝。
    /// </summary>
    private static Shader? _stylizedShader;

    private static Shader StylizedShader()
    {
        if (_stylizedShader != null)
        {
            return _stylizedShader;
        }

        _stylizedShader = new Shader
        {
            Code = @"shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_opaque;

uniform sampler2D albedo_tex : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
uniform vec4 albedo_color : source_color = vec4(1.0);
uniform float alpha_cut = 0.0;
uniform vec3 light_dir = vec3(-0.55, 0.85, 0.35);
uniform float shade_hi = 1.04;
uniform float shade_mid = 0.97;
uniform float shade_lo = 0.89;
uniform vec4 rim_color : source_color = vec4(0.72, 0.82, 1.0, 1.0);
uniform float rim_strength = 0.10;
uniform float gamma_boost = 0.92;

void fragment() {
    vec4 c = texture(albedo_tex, UV) * albedo_color;
    if (alpha_cut > 0.0 && c.a < alpha_cut) { discard; }

    vec3 vn = normalize(NORMAL);
    vec3 wn = normalize((INV_VIEW_MATRIX * vec4(vn, 0.0)).xyz);
    float facing = dot(wn, normalize(light_dir));
    float shade = facing > 0.45 ? shade_hi : (facing > -0.25 ? shade_mid : shade_lo);

    vec3 pigment = pow(max(c.rgb, vec3(0.0)), vec3(gamma_boost));
    pigment *= vec3(1.01, 0.985, 0.95);

    float fres = pow(clamp(1.0 - abs(vn.z), 0.0, 1.0), 2.4);
    pigment += rim_color.rgb * (rim_strength * fres);

    ALBEDO = clamp(pigment * shade, vec3(0.0), vec3(1.0));
    ALPHA = c.a;
}",
        };

        return _stylizedShader;
    }

    private static ShaderMaterial MakeStylizedMaterial(Texture2D albedo, Color tint, bool cutout)
    {
        ShaderMaterial material = new ShaderMaterial { Shader = StylizedShader() };
        material.SetShaderParameter("albedo_tex", albedo);
        material.SetShaderParameter("albedo_color", tint);
        material.SetShaderParameter("alpha_cut", cutout ? 0.35f : 0.0f);

        SkinConfig config = MainFile.Config;
        material.SetShaderParameter("shade_lo", config.StylizedShadeLow);
        material.SetShaderParameter("rim_strength", config.StylizedRim);
        return material;
    }

    /// <summary>
    /// 纯平面：unshaded 直接输出贴图，不用法线、不用灯光 —— 因此不可能出现色块/背面色差。
    /// 这是「平面化」最安全的做法，代价是完全失去体积明暗。
    /// </summary>
    private static Shader? _flatShader;

    private static Shader FlatShader()
    {
        if (_flatShader != null)
        {
            return _flatShader;
        }

        _flatShader = new Shader
        {
            Code = @"shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_opaque;
uniform sampler2D albedo_tex : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
uniform vec4 albedo_color : source_color = vec4(1.0);
uniform float alpha_cut = 0.0;
void fragment() {
    vec4 c = texture(albedo_tex, UV) * albedo_color;
    if (alpha_cut > 0.0 && c.a < alpha_cut) { discard; }
    ALBEDO = c.rgb;
    ALPHA = c.a;
}",
        };

        return _flatShader;
    }

    private static ShaderMaterial MakeFlatMaterial(Texture2D albedo, Color tint, bool cutout)
    {
        ShaderMaterial material = new ShaderMaterial { Shader = FlatShader() };
        material.SetShaderParameter("albedo_tex", albedo);
        material.SetShaderParameter("albedo_color", tint);
        material.SetShaderParameter("alpha_cut", cutout ? 0.35f : 0.0f);
        return material;
    }

    // ---------------- 原厂 ramp 模式 ----------------

    private static readonly Dictionary<string, Texture2D?> RampCache = new Dictionary<string, Texture2D?>(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, Shader> RampShaders = new Dictionary<string, Shader>(StringComparer.OrdinalIgnoreCase);

    /// <summary>按材质名挑 ramp 图：头发 / 皮肤 / 布料各一张（从 model.glb 抽出来的 256x1 渐变条）。</summary>
    private static Texture2D? RampTexture(string materialName)
    {
        string file;
        if (materialName.Contains("hair", StringComparison.OrdinalIgnoreCase))
        {
            file = "hair_RD.png";
        }
        else if (materialName.Contains("body", StringComparison.OrdinalIgnoreCase)
                 || materialName.Contains("face", StringComparison.OrdinalIgnoreCase)
                 || materialName.Contains("brow", StringComparison.OrdinalIgnoreCase)
                 || materialName.Contains("iris", StringComparison.OrdinalIgnoreCase))
        {
            file = "face_RD.png";
        }
        else if (materialName.Contains("cloth", StringComparison.OrdinalIgnoreCase))
        {
            file = "cloth_RD.png";
        }
        else
        {
            return null;
        }

        if (RampCache.TryGetValue(file, out Texture2D? cached))
        {
            return cached;
        }

        Texture2D? texture = null;
        try
        {
            string path = Path.Combine(MainFile.ModDirectory, "assets3d", "ramps", file);
            Image? image = Image.LoadFromFile(path);
            if (image != null)
            {
                texture = ImageTexture.CreateFromImage(image);
            }
            else
            {
                GD.PushWarning($"Skin3DLab: ramp 图读不到 {path}");
            }
        }
        catch (Exception e)
        {
            GD.PushWarning($"Skin3DLab: ramp 图加载失败 {file}: {e.Message}");
        }

        RampCache[file] = texture;
        return texture;
    }

    private static Shader RampShader(bool doubleSided)
    {
        string key = doubleSided ? "double" : "single";
        if (RampShaders.TryGetValue(key, out Shader? cached))
        {
            return cached;
        }

        string cull = doubleSided ? "cull_disabled" : "cull_back";
        Shader shader = new Shader
        {
            Code = $@"shader_type spatial;
render_mode {cull}, depth_draw_opaque, specular_disabled, shadows_disabled;

uniform sampler2D albedo_tex : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
uniform sampler2D ramp_tex : source_color, filter_linear, repeat_disable;
uniform vec4 albedo_color : source_color = vec4(1.0);
uniform float alpha_cut = 0.0;
uniform float ramp_shift = 0.0;

void fragment() {{
    vec4 c = texture(albedo_tex, UV) * albedo_color;
    if (alpha_cut > 0.0 && c.a < alpha_cut) {{ discard; }}
    ALBEDO = c.rgb;
    ALPHA = c.a;
}}

void light() {{
    float ndl = dot(normalize(NORMAL), normalize(LIGHT));
    float x = clamp(ndl * 0.5 + 0.5 + ramp_shift, 0.0, 1.0);
    vec3 ramp = texture(ramp_tex, vec2(x, 0.5)).rgb;
    DIFFUSE_LIGHT += LIGHT_COLOR * ATTENUATION * ramp * ALBEDO / PI;
}}",
        };

        RampShaders[key] = shader;
        return shader;
    }

    private static ShaderMaterial MakeRampMaterial(Texture2D albedo, Color tint, bool cutout, Texture2D ramp, bool doubleSided)
    {
        ShaderMaterial material = new ShaderMaterial { Shader = RampShader(doubleSided) };
        material.SetShaderParameter("albedo_tex", albedo);
        material.SetShaderParameter("ramp_tex", ramp);
        material.SetShaderParameter("albedo_color", tint);
        material.SetShaderParameter("alpha_cut", cutout ? 0.35f : 0.0f);
        material.SetShaderParameter("ramp_shift", MainFile.Config.RampShift);
        return material;
    }

    /// <summary>Sprite2D 上的一次性描边：alpha 外扩 + 压暗，比再渲染一遍模型便宜得多。</summary>
    private static ShaderMaterial? _outline;

    private static ShaderMaterial OutlineMaterial()
    {
        if (_outline != null)
        {
            return _outline;
        }

        Shader shader = new Shader
        {
            Code = @"shader_type canvas_item;
render_mode unshaded;
uniform float width = 1.6;
uniform float levels = 0.0;
uniform vec4 ink : source_color = vec4(0.07, 0.06, 0.09, 1.0);
void fragment() {
    vec2 uv = clamp(UV, vec2(0.0), vec2(1.0));
    vec4 c = texture(TEXTURE, uv);
    vec2 d = TEXTURE_PIXEL_SIZE * width;
    float n = texture(TEXTURE, clamp(uv + vec2(d.x, 0.0), vec2(0.0), vec2(1.0))).a;
    n = max(n, texture(TEXTURE, clamp(uv - vec2(d.x, 0.0), vec2(0.0), vec2(1.0))).a);
    n = max(n, texture(TEXTURE, clamp(uv + vec2(0.0, d.y), vec2(0.0), vec2(1.0))).a);
    n = max(n, texture(TEXTURE, clamp(uv - vec2(0.0, d.y), vec2(0.0), vec2(1.0))).a);
    // 只在已有像素内部压暗，不扩张 alpha —— 否则半透明边缘会出黑边/透明残影。
    float rim = clamp(n - c.a, 0.0, 1.0);
    vec3 rgb = c.rgb;
    if (levels > 1.5) {
        // 2D 侧的色阶压缩：对渲染结果做 posterize，不会像 3D 卡通着色那样在身体上出色块。
        rgb = floor(rgb * levels + 0.5) / levels;
    }
    COLOR = vec4(mix(rgb, ink.rgb, rim * 0.85), c.a);
}",
        };

        _outline = new ShaderMaterial { Shader = shader };
        return _outline;
    }

    /// <summary>给「源材质没有贴图」的 fx 网格一个菲涅尔半透明材质，代替默认白模。</summary>
    private static ShaderMaterial? _fxMaterial;

    private static ShaderMaterial FxMaterial()
    {
        if (_fxMaterial != null)
        {
            return _fxMaterial;
        }

        Shader shader = new Shader
        {
            Code = @"shader_type spatial;
render_mode unshaded, cull_disabled, blend_mix, depth_draw_never, shadows_disabled;
uniform vec4 tint : source_color = vec4(0.62, 0.78, 1.0, 0.28);
uniform float edge_boost = 0.40;
void fragment() {
    float fres = 1.0 - clamp(abs(dot(normalize(NORMAL), normalize(VIEW))), 0.0, 1.0);
    ALBEDO = tint.rgb + fres * 0.30;
    ALPHA = clamp(tint.a + fres * edge_boost, 0.05, 0.85);
}",
        };

        _fxMaterial = new ShaderMaterial { Shader = shader };
        return _fxMaterial;
    }

    /// <summary>一次性把每个网格的名字/面数/包围盒/材质打进日志，用来定位「翅膀为什么不显示」。</summary>
    private static void DumpMeshes(Node3D root)
    {
        foreach (MeshInstance3D mesh in FindMeshes(root))
        {
            Mesh? resource = mesh.Mesh;
            int surfaces = resource?.GetSurfaceCount() ?? 0;
            Aabb box = mesh.GetAabb();
            string mats = "";
            for (int s = 0; s < surfaces; s++)
            {
                Material? material = mesh.GetActiveMaterial(s);
                mats += (s > 0 ? "," : "") + (material?.ResourceName ?? "?");
            }

            GD.Print($"Skin3DLab: mesh '{mesh.Name}' surfaces={surfaces} visible={mesh.Visible} " +
                     $"aabb=({box.Size.X:F2},{box.Size.Y:F2},{box.Size.Z:F2}) mats=[{mats}]");
        }
    }

    /// <summary>
    /// 动作片段播完 → 回待机。die 播完保持倒地，不自动复活。
    /// </summary>
    private void OnAnimationFinished(StringName animName)
    {
        try
        {
            string finished = animName.ToString();

            // 正在播死亡动画时，任何"播完了"的回调都不能把状态抢回待机。
            if (string.Equals(_current, "die", StringComparison.Ordinal))
            {
                return;
            }

            if (finished == "idle" || finished == "die" || !_clips.ContainsKey("idle"))
            {
                return;
            }

            _current = "";
            PlayTrigger("Idle");
        }
        catch (Exception e)
        {
            GD.PushWarning($"Skin3DLab: return-to-idle failed: {e.Message}");
        }
    }

    /// <summary>
    /// 蒙皮模型的 <c>MeshInstance3D.GetAabb()</c> 是绑定姿势（很多资产是 Z-up）的包围盒，
    /// 直接拿来取景会把角色拍扁。用骨架骨骼的世界坐标量高度更接近实际渲染结果。
    /// </summary>
    private static bool TryMeasureSkeleton(Skeleton3D skeleton, out Vector3 min, out Vector3 max, out Vector3 center, out float height)
    {
        min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
        bool any = false;

        Transform3D toWorld = skeleton.GlobalTransform;
        int count = skeleton.GetBoneCount();
        for (int i = 0; i < count; i++)
        {
            Vector3 p = (toWorld * skeleton.GetBoneGlobalPose(i)).Origin;
            min = new Vector3(Mathf.Min(min.X, p.X), Mathf.Min(min.Y, p.Y), Mathf.Min(min.Z, p.Z));
            max = new Vector3(Mathf.Max(max.X, p.X), Mathf.Max(max.Y, p.Y), Mathf.Max(max.Z, p.Z));
            any = true;
        }

        if (!any)
        {
            center = Vector3.Zero;
            height = 0f;
            return false;
        }

        // 骨骼只到头顶/脚尖，向外留一点余量给头发和鞋。
        float pad = (max.Y - min.Y) * 0.04f;
        min.Y -= pad;
        max.Y += pad;
        center = (min + max) * 0.5f;
        height = max.Y - min.Y;
        return true;
    }

    private static bool TryMeasureMeshes(Node3D root, out Vector3 min, out Vector3 max, out Vector3 center, out float height)
    {
        min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
        bool any = false;

        foreach (MeshInstance3D mesh in FindMeshes(root))
        {
            Aabb box = mesh.GetAabb();
            Transform3D transform = mesh.GlobalTransform;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = box.Position + new Vector3(
                    (i & 1) == 0 ? 0f : box.Size.X,
                    (i & 2) == 0 ? 0f : box.Size.Y,
                    (i & 4) == 0 ? 0f : box.Size.Z);
                Vector3 world = transform * corner;
                min = new Vector3(Mathf.Min(min.X, world.X), Mathf.Min(min.Y, world.Y), Mathf.Min(min.Z, world.Z));
                max = new Vector3(Mathf.Max(max.X, world.X), Mathf.Max(max.Y, world.Y), Mathf.Max(max.Z, world.Z));
                any = true;
            }
        }

        center = any ? (min + max) * 0.5f : Vector3.Zero;
        height = any ? max.Y - min.Y : 0f;
        return any;
    }

    private static IEnumerable<MeshInstance3D> FindMeshes(Node root)
    {
        foreach (Node child in root.GetChildren())
        {
            if (child is MeshInstance3D mesh)
            {
                yield return mesh;
            }

            foreach (MeshInstance3D nested in FindMeshes(child))
            {
                yield return nested;
            }
        }
    }
}

