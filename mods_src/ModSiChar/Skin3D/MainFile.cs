using System;
using System.IO;
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace SiChar.Skin3D;

/// <summary>
/// 3D Skin Lab —— 最小可运行的「3D 模型覆盖 2D 战斗立绘」骨架。
///
/// 逆向自工坊 mod <c>TyphlosFoolSkin</c>（作者 amin）的结构，只保留通用主干：
///   1) 运行时用 GltfDocument 读 mod 目录下的 .glb（不需要 Godot 编辑器 / .pck）；
///   2) 每个角色实例挂一个 SubViewport + 正交相机，把 3D 渲染成贴图；
///   3) 用一个 Sprite2D 铺在原版 <c>NCreatureVisuals.Bounds</c> 的矩形里；
///   4) 把原版 Spine 立绘的 alpha 调成 0（不销毁），于是位置 / 受击点 / 布局逻辑全部照旧；
///   5) 补丁 <c>NCreature.SetAnimationTrigger</c>，把游戏状态机的动作名映射到 glb 里的动画。
///
/// 入口三阶段：资源 → Harmony → （可选）设置。每个 hook 单独 try-catch。
/// </summary>
public static class MainFile
{
    public const string ModId = "SiChar";

    /// <summary>挂在 NCreatureVisuals 下的节点名，用来去重和取回 overlay。</summary>
    internal const string OverlayNodeName = "Skin3DLabOverlay";

    internal static string ModDirectory = "";

    internal static SkinConfig Config { get; set; } = new SkinConfig();

    public static void Initialize()
    {
        try
        {
            ModDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "";
            Config = SkinConfig.Load(ModDirectory);

            if (!SkinLibrary.Initialize(ModDirectory, Config))
            {
                GD.PushWarning($"{ModId}: 没找到可用模型（{Path.Combine(ModDirectory, "assets3d")}），外观替换已跳过。");
                return;
            }

            Harmony harmony = new Harmony(ModId);

            // 原版每个战斗单位初始化完 Spine 立绘后触发；在这里替换。
            Patch(harmony, "NCreature._Ready",
                typeof(NCreature), "_Ready", null,
                nameof(CreatureReady), prefix: false);

            // 原版动画状态机唯一的入口；所有 Idle/Attack/Hit/Dead 都从这里过。
            Patch(harmony, "NCreature.SetAnimationTrigger",
                typeof(NCreature), "SetAnimationTrigger", new[] { typeof(string) },
                nameof(AnimationTrigger), prefix: false);

            // 死亡：不依赖 SetAnimationTrigger（自定义立绘可能没有 Spine animator，游戏不会发 Dead）。
            Patch(harmony, "NCreature.StartDeathAnim",
                typeof(NCreature), "StartDeathAnim", new[] { typeof(bool) },
                nameof(CreatureDying), prefix: false);

            // 攻击连段按「打出攻击牌」计数：一次出牌 = 一次调用，多段攻击牌也只算一次。
            Patch(harmony, "CardModel.OnPlayWrapper",
                typeof(CardModel), "OnPlayWrapper",
                new[]
                {
                    typeof(PlayerChoiceContext), typeof(Creature), typeof(bool), typeof(ResourceInfo), typeof(bool),
                },
                nameof(CardPlayed), prefix: true);

            VoiceService.Initialize(ModDirectory, Config);

            // BaseLib 游戏内设置页（失败不影响 3D 外观本身）。
            Skin3DBridge.Register(Config);

            GD.Print($"{ModId}: 3D avatar initialized, target={Config.TargetCharacter}, res={Config.Resolution}.");
        }
        catch (Exception e)
        {
            GD.PushError($"{ModId}: initialize failed: {e}");
        }
    }

    /// <summary>
    /// 攻击牌一打出就调用（prefix，早于动画/结算）。多段攻击牌在游戏里也只调用一次 OnPlayWrapper，
    /// 所以这里计数天然就是「按牌算」，不会被多段 hit 重复触发。
    /// </summary>
    private static void CardPlayed(CardModel __instance)
    {
        try
        {
            if (__instance == null || __instance.Type != CardType.Attack)
            {
                return;
            }

            Player? owner = __instance.Owner;
            string? characterName = owner?.Character?.GetType().Name;
            if (characterName == null ||
                !string.Equals(characterName, Config.TargetCharacter, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            bool aoe = __instance.TargetType == TargetType.AllEnemies || __instance.TargetType == TargetType.RandomEnemy;
            // 0=普通 1=罕见 2=稀有（含先古）
            int voiceTier = __instance.Rarity == CardRarity.Rare || __instance.Rarity == CardRarity.Ancient
                ? 2
                : (__instance.Rarity == CardRarity.Uncommon ? 1 : 0);

            // 卡面总伤害已经不再参与语音/动作判定，这里只留稀有度与是否群攻。
            // 语音：独立模块，出牌瞬间就播（不依赖 3D / overlay）。
            VoiceService.OnAttackCardPlayed(voiceTier, __instance.GetType().Name);

            NCreature? node = owner!.Creature?.GetCreatureNode();
            SkinOverlay? overlay = node?.Visuals?.GetNodeOrNull<SkinOverlay>(OverlayNodeName);
            overlay?.PlayAttackCard(aoe, voiceTier);
        }
        catch (Exception e)
        {
            GD.PushWarning($"{ModId}: card hook failed: {e.Message}");
        }
    }

    private static void Patch(
        Harmony harmony,
        string label,
        Type type,
        string method,
        Type[]? args,
        string callback,
        bool prefix)
    {
        try
        {
            MethodInfo? original = AccessTools.Method(type, method, args);
            if (original == null)
            {
                GD.PushWarning($"{ModId}: hook {label} skipped (method not found).");
                return;
            }

            HarmonyMethod patch = new HarmonyMethod(typeof(MainFile), callback);
            if (prefix)
            {
                harmony.Patch(original, prefix: patch);
            }
            else
            {
                harmony.Patch(original, postfix: patch);
            }
        }
        catch (Exception e)
        {
            // 版本更新把方法签名改掉时，只掉这一个 hook，不影响整个 mod。
            GD.PushWarning($"{ModId}: hook {label} skipped: {e.Message}");
        }
    }

    /// <summary>这个 creature 是不是祀（按角色类名比，与 overlay 挂钩的判定同源）。</summary>
    internal static bool IsTargetCharacter(NCreature? creature)
    {
        try
        {
            string? name = creature?.Entity?.Player?.Character?.GetType().Name;
            return name != null && string.Equals(name, Config.TargetCharacter, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private static void CreatureReady(NCreature __instance)
    {
        try
        {
            if (!SkinLibrary.Ready || __instance == null || !Config.Enable3D)
            {
                return;
            }

            NCreatureVisuals? visuals = __instance.Visuals;
            if (visuals == null || visuals.HasNode(OverlayNodeName))
            {
                return;
            }

            string? characterName = __instance.Entity?.Player?.Character?.GetType().Name;
            if (characterName == null ||
                !string.Equals(characterName, Config.TargetCharacter, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            Node2D? body = visuals.Body;
            Control? bounds = visuals.Bounds;
            if (body == null || bounds == null)
            {
                return;
            }

            SkinOverlay overlay = new SkinOverlay { Name = OverlayNodeName };
            visuals.AddChild(overlay);

            // Bounds 是原版立绘场景里的 Control，已经按角色体型摆好；直接拿来当取景框。
            Rect2 rect = new Rect2(
                visuals.ToLocal(bounds.GlobalPosition),
                bounds.Size * bounds.Scale);

            overlay.Build(rect);
            overlay.BindBody(body);

            // 关键：保留原版节点，只把它变全透明。
            // 它仍然参与 Bounds / VfxSpawnPosition / 缩放 / 朝向 等一切逻辑。
            if (Config.HideVanillaBody)
            {
                body.Modulate = new Color(1f, 1f, 1f, 0f);
            }

            GD.Print($"{ModId}: overlay attached to {characterName} bounds={rect}.");
        }
        catch (Exception e)
        {
            GD.PushError($"{ModId}: attach failed: {e}");
        }
    }

    private static void CreatureDying(NCreature __instance)
    {
        try
        {
            SkinOverlay? overlay = __instance?.Visuals?.GetNodeOrNull<SkinOverlay>(OverlayNodeName);
            overlay?.PlayDeath();
        }
        catch (Exception e)
        {
            GD.PushWarning($"{ModId}: death hook failed: {e.Message}");
        }
    }

    private static void AnimationTrigger(NCreature __instance, string trigger)
    {
        try
        {
            SkinOverlay? overlay = __instance?.Visuals?.GetNodeOrNull<SkinOverlay>(OverlayNodeName);

            // 受击语音只给祀自己播。SetAnimationTrigger 是每个 NCreature 都会调的
            // （敌人被 Doom 打到、化物挨打也会发 "Hit"），以前这里无条件播，
            // 结果敌人受击时也在放祀的受击语音。
            if (IsTargetCharacter(__instance) && string.Equals(trigger, "Hit", StringComparison.OrdinalIgnoreCase))
            {
                VoiceService.OnHurt();
            }
            overlay?.PlayTrigger(trigger);
        }
        catch (Exception e)
        {
            GD.PushWarning($"{ModId}: trigger '{trigger}' failed: {e.Message}");
        }
    }
}
