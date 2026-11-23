using System;
using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace SiChar.Visuals;

/// <summary>
/// 把引擎的 Spine 状态机 trigger 翻译成祀自己的 SpriteFrames 逐帧动画。
///
/// 引擎侧：CreatureCmd.TriggerAnim → NCreature.SetAnimationTrigger(trigger)
///        → _spineAnimator?.SetTrigger(trigger)（自定义视觉没有 Spine，所以什么都不会发生）
/// 我们侧：直接找到场景里的 AnimatedSprite2D，按 trigger 播放对应动画，一次性动画播完回 idle。
///
/// trigger 名字来自 CharacterModel.GenerateAnimator：Idle / Hit / Attack / Cast / PowerUp / Dead / Revive，
/// 对应 Spine 动画名 idle_loop / hurt / attack / cast / cast / die / idle。
/// </summary>
public static class SiSpriteAnim
{
    private const string IdleAnim = "idle";
    private const string DieAnim = "die";

    /// <summary>
    /// 需要每帧兜底的角色视觉节点（祀的 NCreature）。
    /// 之前 idle 完全靠场景里的 `autoplay`：引擎/BaseLib 把场景拆开重挂（
    /// BaseLib 的 SceneConversion 会把我们场景的子节点逐个 RemoveChild/AddChild 到新的
    /// NCreatureVisuals 上）之后，只要哪一步没重放 autoplay，精灵就停在某一帧不动 ——
    /// 表现就是「待机变成只剩那条代码呼吸动画」。这里改成每帧确认在播。
    /// </summary>
    private static readonly List<NCreature> _tracked = new List<NCreature>();

    // 进战斗后头几秒采样几次精灵状态，日志里能直接看出帧有没有在走。
    private static int _samples;

    private static ulong _nextSampleFrame;

    private static ulong _lastFrame;

    /// <summary>trigger → 动画名（大小写不敏感）。</summary>
    public static string? Resolve(string? trigger)
    {
        if (string.IsNullOrEmpty(trigger))
        {
            return null;
        }

        return trigger!.ToLowerInvariant() switch
        {
            "idle" or "relaxed" or "revive" => IdleAnim,
            "hit" => "hurt",
            "attack" => "attack",
            "cast" or "powerup" => "cast",
            "dead" or "die" => DieAnim,
            _ => null,
        };
    }

    /// <summary>登记一个需要每帧确认「在播」的角色视觉节点（由 NCreature._Ready 补丁调用）。</summary>
    public static void Track(NCreature? creature)
    {
        if (creature == null)
        {
            return;
        }

        if (!_tracked.Contains(creature))
        {
            _tracked.Add(creature);
        }
    }

    /// <summary>每帧兜底：精灵停住了就把 idle 重新播起来。</summary>
    public static void EnsureIdleTick()
    {
        // 只在战斗里兜底。房间切换时旧战斗场景正在被拆，这里再去找 AnimatedSprite2D 并 Play
        // 会踩到正在拆的树（原生层崩溃）。
        if (CombatManager.Instance == null || !CombatManager.Instance.IsInProgress)
        {
            if (_tracked.Count > 0)
            {
                _tracked.Clear();
            }

            return;
        }
        // 两个驱动点（NRun / NTargetManager）都会调，一帧只跑一次。
        ulong frame = Engine.GetProcessFrames();
        if (frame == _lastFrame)
        {
            return;
        }
        _lastFrame = frame;

        for (int i = _tracked.Count - 1; i >= 0; i--)
        {
            NCreature creature = _tracked[i];
            if (!GodotObject.IsInstanceValid(creature) || !creature.IsInsideTree())
            {
                _tracked.RemoveAt(i);
                continue;
            }

            try
            {
                EnsureIdle(creature);
            }
            catch (Exception e)
            {
                Log.Warn("[SiChar][ANIM] idle watchdog failed: " + e.Message);
            }
        }
    }

    private static void EnsureIdle(NCreature creature)
    {
        AnimatedSprite2D? sprite = FindSprite(creature);
        if (sprite == null || sprite.SpriteFrames == null || !sprite.SpriteFrames.HasAnimation(IdleAnim))
        {
            return;
        }

        string anim = sprite.Animation.ToString();
        if (anim == DieAnim || (creature.Entity != null && creature.Entity.IsDead))
        {
            return;
        }

        if (_samples < 5 && Engine.GetProcessFrames() >= _nextSampleFrame)
        {
            _samples++;
            _nextSampleFrame = Engine.GetProcessFrames() + 42;
            Log.Info($"[SiChar][ANIM] sprite state #{_samples}: anim={anim} playing={sprite.IsPlaying()} frame={sprite.Frame}/{sprite.SpriteFrames.GetFrameCount(sprite.Animation)} fps={sprite.SpriteFrames.GetAnimationSpeed(sprite.Animation):F1} speedScale={sprite.SpeedScale:F2}");
        }

        if (sprite.IsPlaying())
        {
            return;
        }

        // 受击/施法这类一次性动画播到末帧会自己停住，回到 idle 之外还要兜住「被打断后一直停着」。
        sprite.Play(IdleAnim);
        Log.Info($"[SiChar][ANIM] idle restored (was anim={anim} frame={sprite.Frame})");
    }

    /// <summary>在角色视觉子树里找逐帧精灵（供动画状态机与环绕武器共用）。</summary>
    public static AnimatedSprite2D? FindSprite(Node? node, int depth = 0)
    {
        if (node == null || depth > 12)
        {
            return null;
        }

        for (int i = 0; i < node.GetChildCount(); i++)
        {
            Node child = node.GetChild(i);
            if (child is AnimatedSprite2D sprite && sprite.SpriteFrames != null)
            {
                return sprite;
            }

            AnimatedSprite2D? deep = FindSprite(child, depth + 1);
            if (deep != null)
            {
                return deep;
            }
        }

        return null;
    }

    /// <summary>按 trigger 播放动画。没有素材、没有节点、任何异常都静默跳过。</summary>
    public static void Play(NCreature? creatureNode, string? trigger)
    {
        try
        {
            string? anim = Resolve(trigger);
            if (anim == null)
            {
                return;
            }

            AnimatedSprite2D? sprite = FindSprite(creatureNode);
            if (sprite == null)
            {
                return;
            }

            SpriteFrames frames = sprite.SpriteFrames;
            StringName name = anim;
            if (!frames.HasAnimation(name))
            {
                return;
            }

            bool loop = frames.GetAnimationLoop(name);

            // 循环动画已经在播就别重放：play() 会重置当前帧进度，被反复触发的 idle 会看着卡在开头。
            if (loop && sprite.IsPlaying() && sprite.Animation == name)
            {
                return;
            }

            sprite.Play(name);

            if (loop || anim == DieAnim)
            {
                return;
            }

            double fps = frames.GetAnimationSpeed(name);
            if (fps <= 0.01)
            {
                fps = 24f;
            }

            double length = frames.GetFrameCount(name) / fps;
            SceneTree? tree = sprite.GetTree();
            if (tree == null)
            {
                return;
            }

            string played = anim;
            SceneTreeTimer timer = tree.CreateTimer(length);
            timer.Timeout += () =>
            {
                if (GodotObject.IsInstanceValid(sprite) && sprite.Animation.ToString() == played && frames.HasAnimation(IdleAnim))
                {
                    sprite.Play(IdleAnim);
                }
            };
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][ANIM] play '" + trigger + "' failed: " + e.Message);
        }
    }
}
