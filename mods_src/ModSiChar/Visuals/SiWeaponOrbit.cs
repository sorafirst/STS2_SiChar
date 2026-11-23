using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace SiChar.Visuals;

/// <summary>
/// 环绕祀飞行的武器「玉中身」——平时绕身，攻击时代替角色本体出手。
///
/// 本家参考 Core/Nodes/Vfx/NSovereignBladeVfx.cs（储君那把绕身飞剑）：挂角色节点下、
/// 沿轨道推进、每帧向目标点 lerp、并在人物前后切换层级。
/// 这里轨道是标准椭圆，位置与切线都解析求出，贴图直接挂 Sprite2D，不需要 Spine/Path2D。
///
/// 攻击时序（与引擎对齐）：AttackCommand.Execute 每段伤害前调 CreatureCmd.TriggerAnim，
/// 后者只等 min(waitTime*0.5, 0.25) / waitTime（祀是 0.15s）就落地伤害。
/// 所以突进 0.075s + 横斩 0.085s = 0.16s，刀刃扫过目标的瞬间正好是伤害跳字的时候。
///
/// 为什么不写成 Node2D 子类：本工程是 Microsoft.NET.Sdk + 裸 GodotSharp 引用，
/// 不跑 Godot 源生成器，子类没有引擎方法表，_Process/_Ready 永远不会被调用
/// （第一版就是这样，剑挂上去了但一动不动）。所以这里只创建原生 Node2D/Sprite2D，
/// 由 NRun._Process 的 Harmony 后缀每帧驱动 TickAll。
/// </summary>
public static class SiWeaponOrbit
{
    private const string TexturePath = "res://SiChar/art/weapon/si_weapon.png";

    /// <summary>绕一圈的秒数。</summary>
    private const float OrbitSeconds = 8.4f;

    /// <summary>向目标点追随的速度，越大越贴轨道，越小越有拖尾感。</summary>
    private const float FollowSpeed = 10f;

    /// <summary>剑长 = 角色显示高度 x 这个比例。</summary>
    private const float LengthRatio = 0.80f;

    /// <summary>水平轨道半径 = 角色显示宽度 x 这个比例。</summary>
    private const float RadiusRatio = 1.05f;

    /// <summary>俯视透视压扁系数：垂直半径 = 水平半径 x 这个值。</summary>
    private const float FlattenRatio = 0.34f;

    /// <summary>离镜头近（屏幕下方）时剑放大、远时缩小，做出水平绕圈的纵深。</summary>
    private const float DepthScale = 0.10f;

    /// <summary>轨道中心相对角色精灵中心再往上抬的比例。</summary>
    private const float LiftRatio = 0.10f;

    /// <summary>上下半圈各多一点点起伏，避免像贴纸一样平转。</summary>
    private const float BobAmount = 4f;

    /// <summary>绕行速度的呼吸幅度（时快时慢）。</summary>
    private const float SpeedBreath = 0.28f;

    /// <summary>投影视角造成的角速度非均匀幅度。</summary>
    private const float AngleSkew = 0.22f;

    /// <summary>轻微抖动幅度（半径的百分比）。</summary>
    private const float Jitter = 0.035f;

    /// <summary>刚出过手这段时间内，同一张牌的 CreatureCmd.Damage 不再补一次剑击（避免双重出手）。</summary>
    private const int RecentlyStruckMs = 110;

    /// <summary>单帧最大步长，切出窗口回来时不会瞬移。</summary>
    private const float MaxDelta = 0.05f;

    // ---- 受击格挡 ----

    /// <summary>格挡火花贴图。</summary>
    private const string SparkPath = "res://SiChar/art/weapon/si_guard_spark.png";

    /// <summary>从当前姿态收到格挡位的时间。</summary>
    private const float GuardIn = 0.10f;

    /// <summary>完全挡住（没掉血）时保持格挡姿势的时间。</summary>
    private const float GuardHold = 0.60f;

    /// <summary>被弹开的位移时间。</summary>
    private const float KnockIn = 0.30f;

    /// <summary>弹开后悬停一下再回轨道。</summary>
    private const float KnockHold = 0.22f;

    /// <summary>格挡位朝攻击方那一侧偏出的比例（角色宽度比例）：站到身体轮廓之外，敌方的攻击特效才压不住剑。</summary>
    private const float GuardSideRatio = 0.52f;

    /// <summary>格挡时剑身的倾斜角（从竖直往攻击方压）。</summary>
    private const float GuardTilt = 0.42f;

    /// <summary>格挡位相对胸口的上下偏移（角色高度的比例）。</summary>
    private const float GuardDrop = 0.02f;

    /// <summary>格挡失败后剑被甩到另一侧的横向距离（角色宽度比例，会穿过身体）。</summary>
    private const float KnockCrossRatio = 1.45f;

    /// <summary>格挡失败时先照常挡着，停这么久才崩开。</summary>
    private const float FailHold = 0.10f;

    /// <summary>被弹开时剑身往上飘的高度（角色高度比例）。</summary>
    private const float KnockLiftRatio = 0.20f;

    /// <summary>火花存活时间。</summary>
    private const float SparkLife = 0.34f;

    /// <summary>破盾瞬间的顿帧：先在挡位顶住一下，再被弹飞（读感上才看得出「挡不住」）。</summary>
    private const float KnockWindup = 0.035f;

    /// <summary>被弹开时剑身甩转的角度。</summary>
    private const float KnockSpin = 1.0f;

    /// <summary>弹飞途中往上拱的弧度（px），让轨迹不是一条直线。</summary>
    private const float KnockArc = 14f;

    /// <summary>崩开只需要这么快就到位，之后是震颤与回弹。</summary>
    private const float KnockBurst = 0.055f;

    /// <summary>撞击后的高频震颤幅度（px），随时间衰减。</summary>
    private const float KnockVibrate = 9f;

    // ---- 攻击时序 ----

    /// <summary>出鞘：从轨道位置冲到目标前方。</summary>
    private const float DashTime = 0.075f;

    /// <summary>横斩：从目标前方扫过目标，伤害在这一段里落地。</summary>
    private const float SlashTime = 0.085f;

    /// <summary>收势后等这么久还没有下一段伤害，就回轨道。</summary>
    private const float ChainWindow = 0.12f;

    /// <summary>回轨道的秒数。</summary>
    private const float ReturnTime = 0.22f;

    /// <summary>突进时停在目标前多远处。</summary>
    private const float Backoff = 68f;

    /// <summary>横斩越过目标多远。</summary>
    private const float Through = 36f;

    /// <summary>连续这么多段之后改成贴脸连斩，不再每段都退回去。</summary>
    private const int FlurryAfter = 6;

    /// <summary>残影数量。</summary>
    private const int GhostCount = 3;

    /// <summary>攻击目标记录的保鲜时间（毫秒）。</summary>
    private const ulong PendingLifeMs = 1500;

    private enum Mode
    {
        Orbit,
        Attack,
        Return,
        Guard,
        Knock,
    }

    private sealed class Orbit
    {
        public Node2D Root = null!;

        public Sprite2D Blade = null!;

        public AnimatedSprite2D Body = null!;

        public Creature? Entity;

        public readonly List<Sprite2D> Ghosts = new();

        public readonly List<Vector2> HistPos = new();

        public readonly List<float> HistRot = new();

        public float Phase;

        public Vector2 Smoothed;

        public bool Behind = true;

        public bool Sorted;

        public float BaseScale = 1f;

        public Mode Mode = Mode.Orbit;

        public float ModeTime;

        public Vector2 From;

        public Vector2 Aim;

        public Vector2 PullBack;

        public Vector2 FollowThrough;

        public float SlashSign = 1f;

        public int Streak;

        // 格挡 / 被弹开
        public Vector2 GuardPoint;

        public float GuardRot;

        public Vector2 GuardFrom;

        public float GuardFromRot;

        public float GuardSide = 1f;

        public Vector2 KnockPoint;

        public float KnockRot;

        public Vector2 KnockFrom;

        public float KnockFromRot;

        public bool KnockPending;

        public float KnockAt;

        public float SparkPower = 1f;

        public bool KnockSparkFired;

        public Color SparkTint = Colors.White;

        public Sprite2D? Spark;

        public float SparkAge = -1f;
    }

    private sealed class PendingAttack
    {
        public Creature? Attacker;

        public List<Creature> Targets = new();

        public ulong Stamp;
    }

    private static readonly List<Orbit> Active = new();

    private static PendingAttack? _pending;

    private static MethodInfo? _getTargets;

    private static int _strikeLogs;

    private static ulong _lastStrikeMs;

    /// <summary>一帧只推进一次——NRun 与 NTargetManager 两个驱动点都会调进来。</summary>
    private static ulong _lastFrame = ulong.MaxValue;

    private static Texture2D? _sparkTexture;

    private static bool _loggedFirstTick;

    /// <summary>给角色挂一把环绕武器；已有则直接返回，没素材/没视觉节点返回 false。</summary>
    public static void Attach(NCreature? creature)
    {
        try
        {
            if (creature == null || !GodotObject.IsInstanceValid(creature))
            {
                return;
            }

            for (int i = 0; i < Active.Count; i++)
            {
                Orbit o = Active[i];
                if (GodotObject.IsInstanceValid(o.Root) && o.Root.GetParent() == creature)
                {
                    return;
                }
            }

            AnimatedSprite2D? body = SiSpriteAnim.FindSprite(creature);
            if (body == null)
            {
                Log.Warn("[SiChar][WEAPON] no AnimatedSprite2D under creature node, skip");
                return;
            }

            Texture2D? texture = GD.Load<Texture2D>(TexturePath);
            if (texture == null || texture.GetWidth() <= 0)
            {
                Log.Warn("[SiChar][WEAPON] missing texture " + TexturePath);
                return;
            }

            Vector2 shown = ShownSize(body);
            float length = Math.Max(60f, shown.Y * LengthRatio);
            float scale = length / texture.GetWidth();

            var root = new Node2D { Name = "SiWeaponOrbit" };
            var orbit = new Orbit { Root = root, Body = body, Entity = creature.Entity, BaseScale = scale };

            // 残影先加、剑后加：同层级里后加的盖在上面。
            for (int i = 0; i < GhostCount; i++)
            {
                var ghost = new Sprite2D
                {
                    Name = "Trail" + i,
                    Texture = texture,
                    Centered = true,
                    Scale = new Vector2(scale, scale),
                    Visible = false,
                    Modulate = new Color(1f, 1f, 1f, 0f),
                };
                root.AddChild(ghost);
                orbit.Ghosts.Add(ghost);
            }

            var blade = new Sprite2D
            {
                Name = "Blade",
                Texture = texture,
                Centered = true,
                Scale = new Vector2(scale, scale),
            };
            root.AddChild(blade);
            orbit.Blade = blade;

            creature.AddChild(root);
            root.Position = Vector2.Zero;

            Tick(orbit, 0f, snap: true);
            Active.Add(orbit);

            Log.Info($"[SiChar][WEAPON] orbit attached, blade length {length:F1}px, scale {scale:F4}");
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] attach failed: " + e.Message);
        }
    }

    /// <summary>AttackCommand.Execute 的入口：先记下这次攻击的目标，等 TriggerAnim 来取。</summary>
    public static void NoteAttack(AttackCommand? command)
    {
        try
        {
            Creature? attacker = command?.Attacker;
            if (attacker == null || !(attacker.Player?.Character is Characters.SiCharacter))
            {
                return;
            }

            List<Creature> targets = ResolveTargets(command!);
            if (targets.Count == 0)
            {
                return;
            }

            _pending = new PendingAttack
            {
                Attacker = attacker,
                Targets = targets,
                Stamp = Time.GetTicksMsec(),
            };
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] note attack failed: " + e.Message);
        }
    }

    /// <summary>触发一次剑击。返回 false 表示没有剑，调用方应回退到角色自己的攻击帧。</summary>
    public static bool TryStrike(NCreature? creature)
    {
        try
        {
            Orbit? orbit = Find(creature);
            if (orbit == null)
            {
                return false;
            }

            if (orbit.Mode == Mode.Orbit)
            {
                orbit.Streak = 0;
            }

            int index = orbit.Streak;
            orbit.Streak = index + 1;
            _lastStrikeMs = Time.GetTicksMsec();

            BeginStrike(orbit, ResolveAim(orbit, index), index);

            if (_strikeLogs < 12)
            {
                _strikeLogs++;
                Log.Info($"[SiChar][WEAPON] strike #{index} aim=({orbit.Aim.X:F0},{orbit.Aim.Y:F0}) targets={PendingTargetCount()}");
            }

            return true;
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] strike failed: " + e.Message);
            return false;
        }
    }

    /// <summary>刚出过手（毫秒内），用来防止同一次攻击被 TriggerAnim 和 Damage 各触发一次。</summary>
    public static bool RecentlyStruck(int windowMs)
    {
        return _lastStrikeMs != 0 && Time.GetTicksMsec() - _lastStrikeMs < (ulong)windowMs;
    }

    /// <summary>
    /// 兜底入口：有些攻击牌不走 AttackCommand（直接 CreatureCmd.Damage，比如起笔），
    /// 引擎不会替它触发角色攻击动作，剑也就不会动。这里补一次剑击。
    /// </summary>
    public static bool TryStrikeFromDamage(CardModel? card, CardPlay? cardPlay, Creature? dealer, IEnumerable<Creature>? targets)
    {
        try
        {
            if (cardPlay == null || card == null || targets == null)
            {
                return false;
            }

            if (card.Type != CardType.Attack || RecentlyStruck(RecentlyStruckMs))
            {
                return false;
            }

            Creature? owner = dealer ?? card.Owner?.Creature;
            if (owner == null || !(owner.Player?.Character is Characters.SiCharacter))
            {
                return false;
            }

            var live = new List<Creature>();
            foreach (Creature target in targets)
            {
                if (target != null && target != owner && !target.IsDead && target.Side != owner.Side)
                {
                    live.Add(target);
                }
            }

            if (live.Count == 0)
            {
                return false;
            }

            _pending = new PendingAttack
            {
                Attacker = owner,
                Targets = live,
                Stamp = Time.GetTicksMsec(),
            };

            NCreature? node = owner.GetCreatureNode();
            if (node == null)
            {
                return false;
            }

            if (_strikeLogs < 12)
            {
                _strikeLogs++;
                Log.Info($"[SiChar][WEAPON] strike via damage, card={card.Id}, targets={live.Count}");
            }

            return TryStrike(node);
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] strike from damage failed: " + e.Message);
            return false;
        }
    }

    /// <summary>每帧驱动所有环绕武器；被释放的节点在这里顺手清理。</summary>
    public static void TickAll(float delta)
    {
        // 只在战斗里推进。房间切换时旧战斗场景正在被 SetCurrentScene 拆掉，
        // 这时逐帧去摸它的节点（FindSprite 按 index 遍历子节点）会踩到正在拆的树，
        // 崩在原生层（WER: coreclr.dll / c0000005），托管层看不到异常。
        if (CombatManager.Instance == null || !CombatManager.Instance.IsInProgress)
        {
            ClearAll();
            return;
        }

        if (Active.Count == 0)
        {
            return;
        }

        ulong frame = Engine.GetProcessFrames();
        if (frame == _lastFrame)
        {
            return;
        }

        _lastFrame = frame;

        if (!_loggedFirstTick)
        {
            _loggedFirstTick = true;
            Log.Info("[SiChar][WEAPON] tick driver alive");
        }

        float step = Math.Min(Math.Max(delta, 0f), MaxDelta);

        for (int i = Active.Count - 1; i >= 0; i--)
        {
            Orbit orbit = Active[i];
            try
            {
                if (!GodotObject.IsInstanceValid(orbit.Root) || !GodotObject.IsInstanceValid(orbit.Blade))
                {
                    Active.RemoveAt(i);
                    continue;
                }

                Tick(orbit, step, snap: false);
            }
            catch (Exception e)
            {
                Active.RemoveAt(i);
                Log.Warn("[SiChar][WEAPON] tick failed: " + e.Message);
            }
        }
    }

    /// <summary>战斗结束 / 离场：把挂出去的节点收回，静态表清空，别在别的场景里继续持有它们。</summary>
    public static void ClearAll()
    {
        if (Active.Count == 0)
        {
            return;
        }

        for (int i = 0; i < Active.Count; i++)
        {
            try
            {
                if (GodotObject.IsInstanceValid(Active[i].Root))
                {
                    Active[i].Root.QueueFree();
                }
            }
            catch (Exception)
            {
                // 节点已经在拆了，忽略
            }
        }

        Active.Clear();
    }

    private static void Tick(Orbit orbit, float delta, bool snap)
    {
        AnimatedSprite2D body = orbit.Body;
        if (!GodotObject.IsInstanceValid(body))
        {
            body = orbit.Body = SiSpriteAnim.FindSprite(orbit.Root.GetParent())!;
            if (body == null)
            {
                return;
            }
        }

        Vector2 shown = ShownSize(body);
        if (shown.Y < 1f)
        {
            return;
        }

        // 精灵中心（脚底在原点，精灵中心正好是腰腹），再按比例上抬到胸口。
        Vector2 anchor = orbit.Root.ToLocal(body.GlobalPosition);
        anchor.Y -= shown.Y * LiftRatio;

        float radiusX = shown.X * RadiusRatio;
        float radiusY = radiusX * FlattenRatio;

        float clock = Time.GetTicksMsec() / 1000f;

        if (!snap)
        {
            // 非匀速：绕行速度本身在呼吸，像被甩着走一圈。
            float speedMul = 1f + SpeedBreath * Mathf.Sin(clock * 0.9f) + 0.08f * Mathf.Sin(clock * 3.1f);
            orbit.Phase = Mathf.PosMod(orbit.Phase + delta * speedMul / OrbitSeconds, 1f);
        }

        // 水平圆环投影到 2D 后，角速度在两端快、正前后慢。
        float theta = orbit.Phase * Mathf.Tau;
        float angle = theta + AngleSkew * Mathf.Sin(2f * theta);
        float cos = Mathf.Cos(angle);
        float sin = Mathf.Sin(angle);

        // 轻微抖动：半径和高度各叠两条不同频率的呼吸，避免像机械臂。
        float wobble = 1f + Jitter * Mathf.Sin(clock * 2.3f) + Jitter * 0.6f * Mathf.Sin(clock * 5.7f);
        Vector2 orbitPoint = anchor + new Vector2(radiusX * cos * wobble, radiusY * sin * wobble);
        orbitPoint.Y += Mathf.Sin(angle * 2f) * BobAmount + 2.4f * Mathf.Sin(clock * 4.4f);

        // 贴图剑尖朝 +x，直接取椭圆切线方向：d/dt = (-rx sin, ry cos)
        float tangent = Mathf.Atan2(radiusY * cos, -radiusX * sin) + 0.03f * Mathf.Sin(clock * 3.7f);

        switch (orbit.Mode)
        {
            case Mode.Attack:
                AdvanceAttack(orbit, delta, snap);
                break;
            case Mode.Guard:
                AdvanceGuard(orbit, delta, snap);
                break;
            case Mode.Knock:
                AdvanceKnock(orbit, delta, snap);
                break;
            case Mode.Return:
                AdvanceReturn(orbit, delta, orbitPoint, tangent, snap);
                break;
            default:
                AdvanceOrbit(orbit, delta, orbitPoint, tangent, sin, snap);
                break;
        }

        UpdateTrail(orbit, delta);
        UpdateSpark(orbit, delta, shown);
    }

    private static void AdvanceOrbit(Orbit orbit, float delta, Vector2 target, float tangent, float sin, bool snap)
    {
        orbit.Smoothed = snap ? target : orbit.Smoothed.Lerp(target, Mathf.Min(1f, delta * FollowSpeed));
        orbit.Blade.Position = orbit.Smoothed;
        orbit.Blade.Rotation = tangent;

        // 上半圈（屏幕 y 更小）在人物身后，压暗、缩小一点做纵深。
        bool behind = sin < 0f;
        float depth = Mathf.Clamp(sin, -1f, 1f) * 0.5f + 0.5f;
        float scale = orbit.BaseScale * (1f - DepthScale * 0.5f + DepthScale * depth);
        orbit.Blade.Scale = new Vector2(scale, scale);
        orbit.Blade.Modulate = new Color(1f, 1f, 1f, behind ? 0.85f : 1f);
        SortDepth(orbit, behind);
    }

    private static void AdvanceAttack(Orbit orbit, float delta, bool snap)
    {
        if (!snap)
        {
            orbit.ModeTime += delta;
        }

        float t = orbit.ModeTime;
        Vector2 pos;
        float rot;
        float baseAngle = (orbit.FollowThrough - orbit.PullBack).Angle();

        if (t < DashTime)
        {
            float k = EaseOut(Mathf.Clamp(t / DashTime, 0f, 1f));
            pos = orbit.From.Lerp(orbit.PullBack, k);
            Vector2 dir = orbit.Aim - pos;
            rot = dir.Length() > 0.5f ? dir.Angle() : orbit.Blade.Rotation;
        }
        else if (t < DashTime + SlashTime)
        {
            float k = EaseIn(Mathf.Clamp((t - DashTime) / SlashTime, 0f, 1f));
            pos = orbit.PullBack.Lerp(orbit.FollowThrough, k);
            rot = baseAngle + Mathf.Lerp(-0.95f, 0.75f, k) * orbit.SlashSign;
        }
        else
        {
            float k = EaseOut(Mathf.Clamp((t - DashTime - SlashTime) / 0.14f, 0f, 1f));
            pos = orbit.FollowThrough.Lerp(orbit.PullBack, k * 0.55f);
            rot = baseAngle + 0.75f * orbit.SlashSign;
        }

        orbit.Blade.Position = pos;
        orbit.Blade.Rotation = rot;
        orbit.Blade.Modulate = Colors.White;

        float front = orbit.BaseScale * (1f + DepthScale * 0.5f);
        orbit.Blade.Scale = new Vector2(front, front);

        // 出手时剑永远在角色前面，别被身体挡住。
        SortDepth(orbit, behind: false);

        if (t > DashTime + SlashTime + ChainWindow)
        {
            orbit.Mode = Mode.Return;
            orbit.ModeTime = 0f;
            orbit.From = pos;
        }
    }

    private static void AdvanceReturn(Orbit orbit, float delta, Vector2 orbitPoint, float tangent, bool snap)
    {
        if (!snap)
        {
            orbit.ModeTime += delta;
        }

        float k = EaseInOut(Mathf.Clamp(orbit.ModeTime / ReturnTime, 0f, 1f));
        orbit.Blade.Position = orbit.From.Lerp(orbitPoint, k);
        orbit.Blade.Rotation = Mathf.LerpAngle(orbit.Blade.Rotation, tangent, Mathf.Min(1f, delta * 8f));
        orbit.Blade.Modulate = Colors.White;

        if (k >= 1f)
        {
            orbit.Mode = Mode.Orbit;
            orbit.ModeTime = 0f;
            orbit.Smoothed = orbitPoint;
            orbit.Sorted = false;
            orbit.Blade.Scale = new Vector2(orbit.BaseScale, orbit.BaseScale);
        }
    }

    /// <summary>
    /// 祀受到伤害时的反应：完全挡住就横剑挡在身前，真掉血就被弹开。
    /// 由 Hook.AfterDamageReceived 的补丁调进来（DamageResult 里有 Blocked/Unblocked）。
    /// </summary>
    public static void OnDamaged(Creature? target, DamageResult? result, Creature? dealer)
    {
        try
        {
            if (target == null || result == null || target.IsDead)
            {
                return;
            }

            if (!(target.Player?.Character is Characters.SiCharacter))
            {
                return;
            }

            // 只对敌方的伤害起反应（自己的牌自伤不挡）。
            if (dealer == null || dealer == target || dealer.Side == target.Side)
            {
                return;
            }

            Orbit? orbit = Find(target.GetCreatureNode());
            if (orbit == null || orbit.Mode == Mode.Attack)
            {
                return;
            }

            bool lost = result.UnblockedDamage > 0;
            bool blocked = result.BlockedDamage > 0;
            if (!lost && !blocked)
            {
                return;
            }

            if (lost)
            {
                // 破盾掉血：先从挡位被弹开（没在挡就快速补一个挡再弹）。
                BeginKnock(orbit, dealer);
            }
            else
            {
                BeginGuard(orbit, dealer);
            }
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] guard hook failed: " + e.Message);
        }
    }

    /// <summary>算出格挡位：朝向攻击方一侧、胸腹高度、斜竖。</summary>
    private static bool ResolveGuardFrame(Orbit orbit, Creature? dealer, out Vector2 point, out float rotation, out Vector2 shown)
    {
        point = Vector2.Zero;
        rotation = 0f;
        shown = Vector2.Zero;

        AnimatedSprite2D? body = orbit.Body;
        if (body == null || !GodotObject.IsInstanceValid(body))
        {
            return false;
        }

        shown = ShownSize(body);
        if (shown.Y < 1f)
        {
            return false;
        }

        Vector2 anchor = orbit.Root.ToLocal(body.GlobalPosition);
        anchor.Y -= shown.Y * LiftRatio;

        // 朝攻击方那一侧偏出去（身体轮廓之外），左右敌人对称。
        float side = 1f;
        NCreature? enemyNode = dealer?.GetCreatureNode();
        if (enemyNode != null && GodotObject.IsInstanceValid(enemyNode))
        {
            Vector2 enemyPos = orbit.Root.ToLocal(enemyNode.GlobalPosition);
            if (enemyPos.X < anchor.X)
            {
                side = -1f;
            }
        }

        orbit.GuardSide = side;
        point = anchor + new Vector2(shown.X * GuardSideRatio * side, shown.Y * GuardDrop);
        rotation = -Mathf.Pi * 0.5f + GuardTilt * side;
        return true;
    }

    private static void BeginGuard(Orbit orbit, Creature? dealer, bool spark = true)
    {
        if (!ResolveGuardFrame(orbit, dealer, out Vector2 point, out float rotation, out _))
        {
            return;
        }

        orbit.GuardFrom = orbit.Blade.Position;
        orbit.GuardFromRot = orbit.Blade.Rotation;
        orbit.GuardPoint = point;
        orbit.GuardRot = rotation;
        orbit.KnockPending = false;
        orbit.Mode = Mode.Guard;
        orbit.ModeTime = 0f;

        float scale = orbit.BaseScale * 1.02f;
        orbit.Blade.Scale = new Vector2(scale, scale);

        if (spark)
        {
            ShowSpark(orbit, point);
        }
    }

    private static void AdvanceGuard(Orbit orbit, float delta, bool snap)
    {
        if (!snap)
        {
            orbit.ModeTime += delta;
        }

        float t = orbit.ModeTime;
        float k = EaseOut(Mathf.Clamp(t / GuardIn, 0f, 1f));
        Vector2 pos = orbit.GuardFrom.Lerp(orbit.GuardPoint, k);
        float rot = Mathf.LerpAngle(orbit.GuardFromRot, orbit.GuardRot, k);

        if (orbit.KnockPending && t >= orbit.KnockAt)
        {
            BeginKnockNow(orbit);
            return;
        }

        // 顶住的那一下抖一抖，比静止贴图有重量。
        float shake = Mathf.Max(0f, 1f - t / (GuardIn + 0.16f));
        if (shake > 0f)
        {
            pos += new Vector2(0f, Mathf.Sin(t * 78f) * 2.4f * shake);
            rot += Mathf.Sin(t * 61f) * 0.045f * shake;
        }

        orbit.Blade.Position = pos;
        orbit.Blade.Rotation = rot;
        orbit.Blade.Modulate = Colors.White;

        float scale = orbit.BaseScale * (1.02f + 0.02f * (1f - k));
        orbit.Blade.Scale = new Vector2(scale, scale);

        SortDepth(orbit, behind: false);

        if (t >= GuardIn + GuardHold)
        {
            orbit.Mode = Mode.Return;
            orbit.ModeTime = 0f;
            orbit.From = pos;
        }
    }

    private static void BeginKnock(Orbit orbit, Creature? dealer)
    {
        // 失败也要「先挡着」：没在挡就补一个挡（但先不出火花，火花留给崩开那一刻）。
        if (orbit.Mode != Mode.Guard)
        {
            BeginGuard(orbit, dealer, spark: false);
            if (orbit.Mode != Mode.Guard)
            {
                return;
            }

            orbit.ModeTime = 0f;
        }

        orbit.KnockPending = true;
        orbit.KnockAt = Mathf.Max(orbit.ModeTime, GuardIn) + FailHold;
    }

    private static void BeginKnockNow(Orbit orbit)
    {
        AnimatedSprite2D? body = orbit.Body;
        if (body == null || !GodotObject.IsInstanceValid(body))
        {
            return;
        }

        Vector2 shown = ShownSize(body);

        orbit.KnockFrom = orbit.Blade.Position;
        orbit.KnockFromRot = orbit.Blade.Rotation;

        // 被崩开：从挡位那一侧斜着甩到身体的另一侧（右边敌人就往左飞）。
        float side = orbit.GuardSide;
        orbit.KnockPoint = new Vector2(
            orbit.GuardPoint.X - shown.X * KnockCrossRatio * side,
            orbit.GuardPoint.Y - shown.Y * KnockLiftRatio);
        orbit.KnockRot = orbit.GuardRot - KnockSpin * side;
        orbit.KnockPending = false;
        orbit.KnockSparkFired = false;
        orbit.Mode = Mode.Knock;
        orbit.ModeTime = 0f;
    }

    private static void AdvanceKnock(Orbit orbit, float delta, bool snap)
    {
        if (!snap)
        {
            orbit.ModeTime += delta;
        }

        float t = orbit.ModeTime;
        float total = KnockWindup + KnockBurst + KnockIn + KnockHold;
        Vector2 pos;
        float rot;
        float scale;
        float red = 0f;

        if (t < KnockWindup)
        {
            // 顿帧：先被压住、往后挤一点、微微放大，蓄势之后才崩。
            float k = EaseOut(Mathf.Clamp(t / KnockWindup, 0f, 1f));
            pos = orbit.KnockFrom + new Vector2(7f * k, 3f * k);
            rot = orbit.KnockFromRot - 0.06f * k;
            scale = orbit.BaseScale * (1.02f + 0.06f * k);
            red = 0.35f * k;
        }
        else
        {
            float u = t - KnockWindup;

            // 真正被崩开的那一瞬才炸红色火花（顿帧结束时），提前亮就没有「被打断」的因果感。
            if (!orbit.KnockSparkFired)
            {
                orbit.KnockSparkFired = true;
                ShowSpark(orbit, orbit.GuardPoint, 3.1f, new Color(1f, 0.18f, 0.14f, 1f));
            }

            // 崩开：0.055s 内冲到最远，然后弹回 12% 再稳住 —— 弹簧式的回弹才像撞开。
            float k;
            if (u < KnockBurst)
            {
                k = EaseOut(u / KnockBurst);
            }
            else
            {
                float v = Mathf.Clamp((u - KnockBurst) / Mathf.Max(0.05f, KnockIn), 0f, 1f);
                k = 1f - 0.12f * Mathf.Sin(v * Mathf.Pi) * (1f - v * 0.3f);
            }

            pos = orbit.KnockFrom.Lerp(orbit.KnockPoint, k);
            pos += new Vector2(0f, -Mathf.Sin(Mathf.Clamp(k, 0f, 1f) * Mathf.Pi) * KnockArc);
            rot = Mathf.LerpAngle(orbit.KnockFromRot, orbit.KnockRot, k);

            // 撞击后的高频震颤，快速衰减：这是「被弹开」的核心读感。
            float decay = Mathf.Max(0f, 1f - u / (KnockIn + KnockHold * 0.5f));
            float amp = KnockVibrate * decay * decay;
            pos += new Vector2(Mathf.Sin(u * 95f) * amp, Mathf.Cos(u * 113f) * amp * 0.75f);
            rot += Mathf.Sin(u * 121f) * 0.10f * decay;

            // 被甩开的纵深感。
            scale = orbit.BaseScale * (1.08f - 0.08f * k);

            // 剑身红闪：被甩飞的整个过程中都偏红，0.30s 内褪掉。
            red = Mathf.Max(0f, 1f - u / 0.30f);

            if (u > KnockBurst + KnockIn)
            {
                float hold = Mathf.Clamp((u - KnockBurst - KnockIn) / Mathf.Max(0.05f, KnockHold), 0f, 1f);
                rot += Mathf.Sin(hold * Mathf.Pi * 2f) * 0.06f;
            }
        }

        orbit.Blade.Position = pos;
        orbit.Blade.Rotation = rot;
        orbit.Blade.Modulate = new Color(1f, 1f - 0.62f * red, 1f - 0.70f * red, 1f);
        orbit.Blade.Scale = new Vector2(scale, scale);

        SortDepth(orbit, behind: false);

        if (t >= total)
        {
            orbit.Blade.Modulate = Colors.White;
            orbit.Mode = Mode.Return;
            orbit.ModeTime = 0f;
            orbit.From = pos;
        }
    }

    private static void ShowSpark(Orbit orbit, Vector2 at, float power = 1f, Color? tint = null)
    {
        try
        {
            _sparkTexture ??= GD.Load<Texture2D>(SparkPath);
            if (_sparkTexture == null)
            {
                return;
            }

            if (orbit.Spark == null || !GodotObject.IsInstanceValid(orbit.Spark))
            {
                var spark = new Sprite2D
                {
                    Name = "GuardSpark",
                    Texture = _sparkTexture,
                    Centered = true,
                    Visible = false,
                };
                orbit.Root.AddChild(spark);
                orbit.Spark = spark;
            }

            orbit.Spark.Position = at;
            orbit.SparkAge = 0f;
            orbit.SparkPower = power;
            orbit.SparkTint = tint ?? Colors.White;
            orbit.Spark.Visible = true;
            orbit.Spark.Modulate = orbit.SparkTint;
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][WEAPON] spark failed: " + e.Message);
        }
    }

    private static void UpdateSpark(Orbit orbit, float delta, Vector2 shown)
    {
        Sprite2D? spark = orbit.Spark;
        if (spark == null || !GodotObject.IsInstanceValid(spark) || orbit.SparkAge < 0f)
        {
            return;
        }

        orbit.SparkAge += delta;
        float t = Mathf.Clamp(orbit.SparkAge / SparkLife, 0f, 1f);
        if (t >= 1f)
        {
            spark.Visible = false;
            orbit.SparkAge = -1f;
            return;
        }

        float baseScale = Mathf.Max(0.2f, shown.X * 0.42f / 192f) * orbit.SparkPower;
        float scale = baseScale * (0.55f + 0.85f * EaseOut(t));
        spark.Scale = new Vector2(scale, scale);
        spark.Rotation = t * 0.9f;
        Color tint = orbit.SparkTint;
        spark.Modulate = new Color(tint.R, tint.G, tint.B, 1f - t);
    }

    private static void BeginStrike(Orbit orbit, Vector2 aim, int index)
    {
        Vector2 from = orbit.Blade.Position;
        Vector2 dir = aim - from;
        if (dir.Length() < 1f)
        {
            dir = Vector2.Right;
        }

        dir = dir.Normalized();
        var perp = new Vector2(-dir.Y, dir.X);
        float sign = (index % 2 == 0) ? 1f : -1f;
        float backoff = (index >= FlurryAfter) ? Backoff * 0.5f : Backoff;

        orbit.From = from;
        orbit.Aim = aim;
        orbit.SlashSign = sign;
        orbit.PullBack = aim - dir * backoff + perp * (sign * 12f);
        orbit.FollowThrough = aim + dir * Through + perp * (sign * 6f);
        orbit.Mode = Mode.Attack;
        orbit.ModeTime = 0f;
    }

    private static Vector2 ResolveAim(Orbit orbit, int index)
    {
        PendingAttack? pending = _pending;
        if (pending != null && pending.Attacker == orbit.Entity && Time.GetTicksMsec() - pending.Stamp < PendingLifeMs)
        {
            int count = pending.Targets.Count;
            for (int i = 0; i < count; i++)
            {
                Creature target = pending.Targets[(index + i) % count];
                if (target.IsDead)
                {
                    continue;
                }

                NCreature? node = target.GetCreatureNode();
                if (node != null && GodotObject.IsInstanceValid(node))
                {
                    return orbit.Root.ToLocal(node.VfxSpawnPosition);
                }
            }
        }

        // 没有目标信息就朝角色正前方挥一下，至少不会原地空转。
        AnimatedSprite2D body = orbit.Body;
        Vector2 shown = ShownSize(body);
        Vector2 anchor = orbit.Root.ToLocal(body.GlobalPosition);
        anchor.Y -= shown.Y * LiftRatio;
        return anchor + new Vector2(shown.X * RadiusRatio * 1.3f, 0f);
    }

    private static void UpdateTrail(Orbit orbit, float delta)
    {
        bool attacking = orbit.Mode != Mode.Orbit;

        if (attacking)
        {
            orbit.HistPos.Add(orbit.Blade.Position);
            orbit.HistRot.Add(orbit.Blade.Rotation);
            if (orbit.HistPos.Count > 32)
            {
                orbit.HistPos.RemoveAt(0);
                orbit.HistRot.RemoveAt(0);
            }
        }

        for (int i = 0; i < orbit.Ghosts.Count; i++)
        {
            Sprite2D ghost = orbit.Ghosts[i];
            if (!GodotObject.IsInstanceValid(ghost))
            {
                continue;
            }

            if (!attacking)
            {
                ghost.Visible = false;
                continue;
            }

            int sample = orbit.HistPos.Count - 1 - (i + 1) * 2;
            if (sample < 0)
            {
                ghost.Visible = false;
                continue;
            }

            ghost.Visible = true;
            ghost.Position = orbit.HistPos[sample];
            ghost.Rotation = orbit.HistRot[sample];
            ghost.Scale = orbit.Blade.Scale;
            float alpha = (orbit.Mode == Mode.Knock ? 0.62f : 0.40f) / (i + 1);
            ghost.Modulate = new Color(1f, 1f, 1f, alpha);
        }

        if (!attacking && orbit.HistPos.Count > 0)
        {
            orbit.HistPos.Clear();
            orbit.HistRot.Clear();
        }
    }

    private static Orbit? Find(NCreature? creature)
    {
        if (creature == null || !GodotObject.IsInstanceValid(creature))
        {
            return null;
        }

        for (int i = 0; i < Active.Count; i++)
        {
            Orbit orbit = Active[i];
            if (GodotObject.IsInstanceValid(orbit.Root) && orbit.Root.GetParent() == creature)
            {
                return orbit;
            }
        }

        return null;
    }

    private static int PendingTargetCount()
    {
        return _pending?.Targets.Count ?? 0;
    }

    /// <summary>反射读 AttackCommand.GetPossibleTargets（私有、纯函数，不碰 Rng，多目标/随机目标都覆盖）。</summary>
    private static List<Creature> ResolveTargets(AttackCommand command)
    {
        var list = new List<Creature>();

        try
        {
            _getTargets ??= AccessTools.Method(typeof(AttackCommand), "GetPossibleTargets");
            if (_getTargets?.Invoke(command, null) is IEnumerable raw)
            {
                foreach (object item in raw)
                {
                    if (item is Creature creature && !creature.IsDead)
                    {
                        list.Add(creature);
                    }
                }
            }
        }
        catch
        {
            // 没有目标（例如随机目标尚未选定）就算了，剑会朝正前方挥。
        }

        return list;
    }

    private static float EaseOut(float t)
    {
        return 1f - (1f - t) * (1f - t);
    }

    private static float EaseIn(float t)
    {
        return t * t;
    }

    private static float EaseInOut(float t)
    {
        return t * t * (3f - 2f * t);
    }

    /// <summary>把武器节点插到角色视觉节点前（身后）或后（身前）。</summary>
    private static void SortDepth(Orbit orbit, bool behind)
    {
        if (orbit.Sorted && orbit.Behind == behind)
        {
            return;
        }

        Node? parent = orbit.Root.GetParent();
        if (parent == null || orbit.Body.GetParent() != parent)
        {
            return;
        }

        orbit.Sorted = true;
        orbit.Behind = behind;

        int bodyIndex = orbit.Body.GetIndex();
        int myIndex = orbit.Root.GetIndex();

        // MoveChild 的索引在摘除自身后会偏移，先折算成「摘掉我之后」的位置
        int bodyAfterRemoval = bodyIndex > myIndex ? bodyIndex - 1 : bodyIndex;
        int targetIndex = behind ? bodyAfterRemoval : bodyAfterRemoval + 1;
        targetIndex = Math.Clamp(targetIndex, 0, parent.GetChildCount() - 1);

        if (myIndex != targetIndex)
        {
            parent.MoveChild(orbit.Root, targetIndex);
        }
    }

    /// <summary>精灵当前帧的屏幕尺寸（AnimatedSprite2D 没有 GetRect，只能查 SpriteFrames）。</summary>
    private static Vector2 ShownSize(AnimatedSprite2D sprite)
    {
        SpriteFrames? frames = sprite.SpriteFrames;
        if (frames == null)
        {
            return Vector2.Zero;
        }

        StringName anim = sprite.Animation;
        int count = frames.GetFrameCount(anim);
        if (count <= 0)
        {
            return Vector2.Zero;
        }

        int frame = Math.Clamp(sprite.Frame, 0, count - 1);
        Texture2D? texture = frames.GetFrameTexture(anim, frame);
        if (texture == null)
        {
            return Vector2.Zero;
        }

        Vector2 size = texture.GetSize();
        Vector2 scale = sprite.GlobalScale;
        return new Vector2(Math.Abs(size.X * scale.X), Math.Abs(size.Y * scale.Y));
    }
}