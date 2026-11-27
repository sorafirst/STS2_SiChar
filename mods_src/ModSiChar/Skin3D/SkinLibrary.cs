using System;
using System.Collections.Generic;
using System.IO;
using Godot;

namespace SiChar.Skin3D;

/// <summary>
/// 运行时 glb 导入 / 动画提取 / 轨道重定向。
///
/// 这是整套方案里唯一「不依赖 Godot 编辑器」的关键：
/// <c>GltfDocument.AppendFromFile</c> 直接把 .glb 读成场景树，和编辑器导入结果一致。
///
/// 关于轨道：源文件里动画是「节点 TRS」轨道（形如 <c>root/Bip001/.../Bip001_Head</c>），
/// Godot 导入时会把 skin 的关节节点折叠成 <c>Skeleton3D</c> 骨骼，轨道变成
/// <c>.../Skeleton3D:Bip001_Head</c>。这里按「骨骼名」统一重定向，两种情况都能吃。
/// </summary>
internal static class SkinLibrary
{
    /// <summary>约定：assets3d/model.glb 是模型；assets3d/&lt;动作&gt;.glb 是单独的动作片段。</summary>
    private static readonly string[] KnownClips = { "idle", "attack_1", "attack_2", "attack_3", "attack_4", "attack_5", "hurt", "die" };

    private static readonly Dictionary<string, string> ClipFiles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    private static readonly Dictionary<string, Animation> RawClipCache = new Dictionary<string, Animation>(StringComparer.OrdinalIgnoreCase);

    /// <summary>承担整体位移的骨骼：Bip001 是主运动骨，IK/ActorRef 跟着它走。</summary>
    private static readonly HashSet<string> MotionBones = new HashSet<string>(StringComparer.Ordinal)
    {
        "Root",
        "Bip001",
        "IK_Root",
        "ActorRef_Root",
    };

    private static string _assetDirectory = "";

    internal static bool Ready { get; private set; }

    internal static string ModelPath => Path.Combine(_assetDirectory, "model.glb");

    internal static bool Initialize(string modDirectory, SkinConfig _)
    {
        _assetDirectory = Path.Combine(modDirectory, "assets3d");
        ClipFiles.Clear();
        RawClipCache.Clear();

        if (!File.Exists(ModelPath))
        {
            Ready = false;
            return false;
        }

        foreach (string key in KnownClips)
        {
            string path = Path.Combine(_assetDirectory, key + ".glb");
            if (File.Exists(path))
            {
                ClipFiles[key] = path;
            }
        }

        Ready = true;
        return true;
    }

    internal static Node3D? ImportModel()
    {
        return ImportGltf(ModelPath);
    }

    private static Node3D? ImportGltf(string path)
    {
        GltfDocument document = new GltfDocument();
        GltfState state = new GltfState();
        try
        {
            Error error = document.AppendFromFile(path, state, 0u, "");
            if (error != Error.Ok)
            {
                GD.PushError($"Skin3DLab: {Path.GetFileName(path)} 解析失败：{error}");
                return null;
            }

            // bakeFps=30 / 不对动画做裁剪，和编辑器默认导入行为一致。
            return document.GenerateScene(state, 30f, false, true) as Node3D;
        }
        catch (Exception e)
        {
            GD.PushError($"Skin3DLab: {Path.GetFileName(path)} 导入异常：{e}");
            return null;
        }
        finally
        {
            state.Dispose();
            document.Dispose();
        }
    }

    /// <summary>
    /// 取一段动画并重定向到目标骨架。
    /// 优先用 assets3d/&lt;key&gt;.glb，没有就退回 model.glb 自带的动画；再没有就用第一条动画。
    /// </summary>
    internal static Animation? ResolveClip(string key, Node3D actor, AnimationPlayer player)
    {
        Animation? raw = null;

        if (ClipFiles.TryGetValue(key, out string? clipPath))
        {
            raw = LoadRawFromFile(key, clipPath);
        }

        if (raw == null)
        {
            raw = FindAnimationInPlayer(player, key);
        }

        if (raw == null)
        {
            raw = FirstAnimation(player);
        }

        return raw == null ? null : Retarget(raw, actor);
    }

    private static Animation? LoadRawFromFile(string key, string path)
    {
        if (RawClipCache.TryGetValue(key, out Animation? cached))
        {
            return cached;
        }

        Node3D? clipRoot = ImportGltf(path);
        if (clipRoot == null)
        {
            return null;
        }

        try
        {
            AnimationPlayer? clipPlayer = clipRoot.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
            Animation? anim = clipPlayer == null ? null : FirstAnimation(clipPlayer);
            if (anim == null)
            {
                return null;
            }

            // 片段所在的临时场景马上要 Free，这里先复制一份，避免拿到失效的原生资源。
            Animation copy = (Animation)anim.Duplicate(true);
            RawClipCache[key] = copy;
            return copy;
        }
        finally
        {
            clipRoot.Free();
        }
    }

    private static Animation? FirstAnimation(AnimationPlayer player)
    {
        AnimationLibrary? library = player.GetAnimationLibrary("");
        if (library == null)
        {
            return null;
        }

        foreach (StringName name in library.GetAnimationList())
        {
            Animation anim = library.GetAnimation(name);
            if (anim != null)
            {
                return anim;
            }
        }

        return null;
    }

    private static Animation? FindAnimationInPlayer(AnimationPlayer player, string key)
    {
        AnimationLibrary? library = player.GetAnimationLibrary("");
        if (library == null)
        {
            return null;
        }

        foreach (StringName name in library.GetAnimationList())
        {
            if (string.Equals(name.ToString(), key, StringComparison.OrdinalIgnoreCase))
            {
                return library.GetAnimation(name);
            }
        }

        return null;
    }

    private static Animation Retarget(Animation source, Node3D actor)
    {
        Animation anim = (Animation)source.Duplicate(true);
        Dictionary<string, string> bones = CollectBones(actor);
        int moved = 0;
        int removed = 0;

        for (int i = anim.GetTrackCount() - 1; i >= 0; i--)
        {
            string trackPath = anim.TrackGetPath(i).ToString();
            int colon = trackPath.IndexOf(':');
            string nodePart = colon >= 0 ? trackPath.Substring(0, colon) : trackPath;
            string bonePart = colon >= 0 ? trackPath.Substring(colon + 1) : "";

            // 1) 目标场景里真有这个节点（非骨骼道具/挂点），原样保留
            if (nodePart.Length > 0 && actor.GetNodeOrNull(new NodePath(nodePart)) != null)
            {
                continue;
            }

            // 2) 源文件里是「节点 TRS」轨道，目标里这个节点已经被 Godot 折叠成骨骼：
            //    按骨骼名重写成 "Skeleton3D:BoneName"，类型不变（Position/Rotation/Scale 一一对应）
            string boneName = bonePart.Length > 0 ? bonePart : LastSegment(nodePart);
            if (boneName.Length > 0 && bones.TryGetValue(boneName, out string? bonePath))
            {
                anim.TrackSetPath(i, new NodePath(bonePath));
                moved++;
                continue;
            }

            // 3) 退一步按节点名找
            Node3D? byName = FindNodeByName(actor, LastSegment(nodePart));
            if (byName != null)
            {
                string path = actor.GetPathTo(byName).ToString();
                anim.TrackSetPath(i, new NodePath(bonePart.Length > 0 ? path + ":" + bonePart : path));
                moved++;
                continue;
            }

            anim.RemoveTrack(i);
            removed++;
        }

        GD.Print($"Skin3DLab: retarget '{source.ResourceName}' tracks={anim.GetTrackCount()} rewritten={moved} dropped={removed}");
        FlattenRootMotion(anim);
        return anim;
    }

    /// <summary>
    /// 源动作带位移（攻击会整个向前冲 4 个单位、受击后撤 1.4），直接播会冲出取景框。
    /// 把承担位移的骨骼的 X/Z 钉在首帧，只保留 Y（起伏/下蹲），即「原地化」。
    /// 同时兼容两种轨道路径：骨骼轨 <c>.../Skeleton3D:Bip001</c> 和节点轨 <c>.../Bip001</c>。
    /// </summary>
    private static void FlattenRootMotion(Animation anim)
    {
        int positionTracks = 0;
        int flattened = 0;
        string sample = "";

        for (int i = 0; i < anim.GetTrackCount(); i++)
        {
            if (anim.TrackGetType(i) != Animation.TrackType.Position3D)
            {
                continue;
            }

            positionTracks++;
            string path = anim.TrackGetPath(i).ToString();
            if (sample.Length < 160)
            {
                sample += (sample.Length > 0 ? " | " : "") + path;
            }

            if (!IsMotionTrack(path))
            {
                continue;
            }

            int keys = anim.TrackGetKeyCount(i);
            if (keys == 0)
            {
                continue;
            }

            // 注意：不能钉在「各自片段的首帧」——每段首帧的 Z 本来就不同
            // （attack_1=0、attack_2=3.05、attack_3=3.44、attack_4=6.06），
            // 那样切段时角色会按差值一路位移，几段之后就飞出取景框。
            // 统一归到 0，只保留 Y（起伏/下蹲）。
            for (int k = 0; k < keys; k++)
            {
                Vector3 value = anim.TrackGetKeyValue(i, k).AsVector3();
                anim.TrackSetKeyValue(i, k, new Vector3(0f, value.Y, 0f));
            }

            flattened++;
        }

        GD.Print($"Skin3DLab: motion scan '{anim.ResourceName}' posTracks={positionTracks} flattened={flattened} sample=[{sample}]");
    }

    private static bool IsMotionTrack(string path)
    {
        string bone = path;
        int colon = bone.LastIndexOf(':');
        if (colon >= 0)
        {
            bone = bone.Substring(colon + 1);
        }

        int slash = bone.LastIndexOf('/');
        if (slash >= 0)
        {
            bone = bone.Substring(slash + 1);
        }

        if (MotionBones.Contains(bone))
        {
            return true;
        }

        // 兜底：顶点根骨在部分骨架里叫 Bip001_Root / RootMotion 之类
        return bone.StartsWith("Bip001", StringComparison.Ordinal) && bone.IndexOf('_') < 0;
    }

    /// <summary>骨骼名 → "骨架节点路径:骨骼名"，大骨架优先。</summary>
    private static Dictionary<string, string> CollectBones(Node3D actor)
    {
        Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Skeleton3D skeleton in FindSkeletons(actor))
        {
            string path = actor.GetPathTo(skeleton).ToString();
            int count = skeleton.GetBoneCount();
            for (int i = 0; i < count; i++)
            {
                string boneName = skeleton.GetBoneName(i).ToString();
                if (!map.ContainsKey(boneName))
                {
                    map[boneName] = path + ":" + boneName;
                }
            }
        }

        return map;
    }

    internal static List<Skeleton3D> FindSkeletons(Node root)
    {
        List<Skeleton3D> list = new List<Skeleton3D>();
        CollectSkeletons(root, list);
        list.Sort((a, b) => b.GetBoneCount().CompareTo(a.GetBoneCount()));
        return list;
    }

    private static void CollectSkeletons(Node node, List<Skeleton3D> list)
    {
        if (node is Skeleton3D skeleton)
        {
            list.Add(skeleton);
        }

        foreach (Node child in node.GetChildren())
        {
            CollectSkeletons(child, list);
        }
    }

    private static string LastSegment(string path)
    {
        if (string.IsNullOrEmpty(path) || path == ".")
        {
            return "";
        }

        int slash = path.LastIndexOf('/');
        return slash >= 0 ? path.Substring(slash + 1) : path;
    }

    private static Node3D? FindNodeByName(Node root, string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }

        foreach (Node child in root.GetChildren())
        {
            if (child is Node3D node3D && string.Equals(child.Name.ToString(), name, StringComparison.Ordinal))
            {
                return node3D;
            }

            Node3D? nested = FindNodeByName(child, name);
            if (nested != null)
            {
                return nested;
            }
        }

        return null;
    }
}
