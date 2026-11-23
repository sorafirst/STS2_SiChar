using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using SiChar.Characters;

namespace SiChar.Patches;

/// <summary>
/// 营地（火堆）立绘。
/// BaseLib 的 NRestSiteCharacterFactory 要求源场景带 ControlRoot / %Hitbox / ThoughtBubble* 与 SpineSprite，
/// 我们只有一张静态图，走它的转换路径两次都炸（先 NullReference 在 CopyControlProperties，
/// 直接把 png 塞进 RestSiteAnimPath 则是 CompressedTexture2D → PackedScene 的 InvalidCast）。
/// 所以不碰转换器：让原版照旧加载骨魔女场景，房间 _Ready 之后把 SpineSprite 藏掉、挂上我们的 Sprite2D。
///
/// 两条硬约束（都是踩出来的）：
///   1. 挂节点必须延后一帧（CallDeferred）：这个后缀跑在 NSceneContainer.SetCurrentScene → AddChildSafely
///      的 NodeAdded 信号链里，场景树正在换代，当场插节点会把 Godot 子树状态改到一半。
///   2. 每一步都先 IsInstanceValid 再碰节点：节点可能已经在同一帧里被释放，直接调 GetChildren/GetClass
///      会崩在原生层（WER 里是 coreclr.dll / c0000005，托管层看不到异常）。
/// 每个阶段都有 [SiChar][REST] 日志，用来区分「崩在延后调用之前」还是「崩在我们里面」。
/// </summary>
[HarmonyPatch(typeof(NRestSiteRoom), "_Ready")]
internal static class RestSiteCharacterArtPatch
{
    private const string ArtPath = "res://SiChar/art/si_rest_site.png";

    private static void Postfix(NRestSiteRoom __instance)
    {
        try
        {
            foreach (NRestSiteCharacter character in __instance.Characters)
            {
                if (character?.Player?.Character is not SiCharacter)
                {
                    continue;
                }

                NRestSiteCharacter captured = character;
                Log.Info("[SiChar][REST] room ready, queueing deferred dress");
                Callable.From(() =>
                {
                    Log.Info("[SiChar][REST] deferred callback fired");
                    try
                    {
                        Dress(captured);
                    }
                    catch (Exception e)
                    {
                        Log.Warn("[SiChar][REST] dress failed: " + e.GetType().Name + ": " + e.Message);
                    }
                }).CallDeferred();
            }
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][REST] rest art hook failed: " + e.GetType().Name + ": " + e.Message);
        }
    }

    private static void Dress(Node character)
    {
        if (character == null || !GodotObject.IsInstanceValid(character))
        {
            Log.Info("[SiChar][REST] character gone before dress, skip");
            return;
        }

        if (!character.IsInsideTree())
        {
            Log.Info("[SiChar][REST] character not in tree, skip");
            return;
        }

        Log.Info("[SiChar][REST] dressing; children=" + character.GetChildCount());

        if (character.GetNodeOrNull<Sprite2D>("SiRestArt") != null)
        {
            Log.Info("[SiChar][REST] already dressed, skip");
            return;
        }

        HideSpine(character);
        Log.Info("[SiChar][REST] spine hidden");

        Texture2D? art = ResourceLoader.Load<Texture2D>(ArtPath);
        if (art == null)
        {
            GD.PushWarning($"[SiChar] rest site art missing: {ArtPath}");
            return;
        }

        // 原版角色节点原点在脚底锚点，骨魔女的骨骼往上长；静态图按同样的锚点往上偏。
        character.AddChild(new Sprite2D
        {
            Name = "SiRestArt",
            Texture = art,
            Position = new Vector2(0f, -260f),
            Scale = new Vector2(0.62f, 0.62f),
        });

        Log.Info("[SiChar][REST] portrait attached");
    }

    /// <summary>
    /// 用引擎自带的 FindChildren 找 SpineSprite，而不是自己递归 GetChildren + GetClass：
    /// 后者每一层都要跨原生边界取字符串类名，节点在换代时容易被读到一半（原生层崩溃，托管层看不到）。
    /// </summary>
    private static void HideSpine(Node character)
    {
        Godot.Collections.Array<Node> spines = character.FindChildren("*", "SpineSprite", true, false);
        foreach (Node node in spines)
        {
            if (node != null && GodotObject.IsInstanceValid(node) && node is CanvasItem canvasItem)
            {
                canvasItem.Visible = false;
            }
        }

        Log.Info("[SiChar][REST] spine nodes hidden=" + spines.Count);
    }
}
