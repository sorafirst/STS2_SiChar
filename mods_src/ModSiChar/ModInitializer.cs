using System;
using System.IO;
using BaseLib.Config;
using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace SiChar;

[ModInitializer(nameof(Initialize))]
public static class ModInitializer
{
    public static void Initialize()
    {
        Log.Info("[SiChar] character mod initializer ran");

        // 玩家反馈问题时，日志里要有明确的一行「哪个版本、从哪个目录加载」：
        // 本地 mods/SiChar 与工坊 workshop/content/... 可能并存，而且玩家常常还留着旧版本。
        try
        {
            string location = Assembly.GetExecutingAssembly().Location ?? "<unknown>";
            string version = "?";
            string? dir = string.IsNullOrEmpty(location) ? null : Path.GetDirectoryName(location);
            if (!string.IsNullOrEmpty(dir))
            {
                string manifest = Path.Combine(dir!, "SiChar.json");
                if (File.Exists(manifest))
                {
                    Match match = Regex.Match(File.ReadAllText(manifest), @"""version""\s*:\s*""([^""]+)""");
                    if (match.Success)
                    {
                        version = match.Groups[1].Value;
                    }
                }
            }

            Log.Info($"[SiChar] build {version} loaded from {location}");
        }
        catch (Exception ex)
        {
            Log.Warn("[SiChar] version probe failed: " + ex.GetType().Name + ": " + ex.Message);
        }

        // The game loads mod assemblies with LoadFromAssemblyPath, which skips Godot's own
        // assembly scan. Without this call a .tscn inside the mod cannot resolve a C# script
        // (symptom: "Cannot get class ''" and the node degrades to a bare Control/Node2D).
        try
        {
            Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(Assembly.GetExecutingAssembly());
            Log.Info("[SiChar] Godot script lookup registered for mod assembly");
        }
        catch (Exception ex)
        {
            Log.Warn("[SiChar] script lookup registration failed: " + ex.GetType().Name + ": " + ex.Message);
        }

        // 模组设置：设置 → 模组配置 (BaseLib) → 祀（BGM 开关 + 音量滑块）。
        try
        {
            ModConfigRegistry.Register("SiChar", new Config.SiCharConfig());
            Log.Info("[SiChar] mod config registered");
        }
        catch (Exception ex)
        {
            Log.Warn("[SiChar] mod config registration failed: " + ex.GetType().Name + ": " + ex.Message);
        }

        try
        {
            // 化物卡的卡面文字走 BaseLib 的 DescriptionOverrides 事件，只订阅一次。
            Descriptions.SiDescriptionOverride.Install();
        }
        catch (Exception ex)
        {
            Log.Error("[SiChar] description override install failed: " + ex.GetType().Name + ": " + ex.Message);
        }

        // 逐类安装，而不是一次 PatchAll：只要有一个补丁类对不上（游戏更新后同名重载变多、
        // 方法被改名都是常态），PatchAll 会直接抛异常并把后面所有类一起丢掉 ——
        // v0.113.0 就是这样：CombatManager.RemoveCreature 多了一个 private 重载，
        // 报 "Ambiguous match" 之后剑、格挡、BGM、卡面 FuelFree 全部静默失效。
        Harmony harmony = new Harmony("nono.sts2.sichar");
        int installed = 0;
        int failed = 0;
        foreach (Type type in typeof(ModInitializer).Assembly.GetTypes())
        {
            if (!Attribute.IsDefined(type, typeof(HarmonyPatch)))
            {
                continue;
            }

            try
            {
                harmony.CreateClassProcessor(type).Patch();
                installed++;
            }
            catch (Exception ex)
            {
                failed++;
                Log.Error("[SiChar] patch class " + type.Name + " skipped: " + ex.GetType().Name + ": " + ex.Message);
            }
        }

        Log.Info("[SiChar] patches installed: " + installed + (failed > 0 ? ", skipped " + failed : ", none skipped"));

        // 3D 战斗立绘（独立子系统）：内部自己挂 Harmony、读 assets3d、注册 BaseLib 配置页。
        try
        {
            SiChar.Skin3D.MainFile.Initialize();
        }
        catch (Exception ex)
        {
            Log.Error("[SiChar] 3D avatar init failed: " + ex.GetType().Name + ": " + ex.Message);
        }
    }
}
