using System;
using System.Collections.Generic;
using System.IO;
using Godot;

namespace SiChar.Skin3D;

/// <summary>
/// 战斗语音 —— 独立模块，和 3D 动画完全解耦。
///
/// 目录结构：assets3d/voice/&lt;lang&gt;/&lt;group&gt;_N.wav，lang = cn / jp / en / kr。
/// 分流：普通 → attack_1..5；罕见 → combo / skill_1 / skill_2 / heavy；稀有 → ult。
/// 全场一个播放器，新语音直接打断旧的；攻击语音播放后的 VoiceProtectMs 内不被受击打断。
/// </summary>
internal static class VoiceService
{
    private readonly record struct VoiceEntry(AudioStream Stream, string File);

    private static readonly Dictionary<string, Dictionary<string, List<VoiceEntry>>> PoolsByLang =
        new Dictionary<string, Dictionary<string, List<VoiceEntry>>>(StringComparer.OrdinalIgnoreCase);

    private static AudioStreamPlayer? _player;
    private static SkinConfig _config = new SkinConfig();

    private static string _playingKind = "";
    private static ulong _playStartMs;

    private static string CurrentLang => NormalizeLang(_config.VoiceLanguage);

    internal static string NormalizeLang(string? lang)
    {
        string value = (lang ?? "CN").Trim().ToUpperInvariant();
        return value switch
        {
            "JP" or "JA" => "jp",
            "EN" => "en",
            "KR" or "KO" => "kr",
            _ => "cn",
        };
    }

    internal static void Initialize(string modDirectory, SkinConfig config)
    {
        _config = config;
        PoolsByLang.Clear();

        try
        {
            string root = Path.Combine(modDirectory, "assets3d", "voice");
            if (!Directory.Exists(root))
            {
                GD.PushWarning($"SiChar: voice dir missing: {root}");
                return;
            }

            foreach (string dir in Directory.GetDirectories(root))
            {
                string lang = NormalizeLang(Path.GetFileName(dir));
                LoadFolder(dir, lang);
            }

            // 兼容旧布局：voice/*.wav 直接放在根目录时按中文处理。
            LoadFolder(root, "cn", "*.wav");

            List<string> summary = new List<string>();
            foreach (KeyValuePair<string, Dictionary<string, List<VoiceEntry>>> lang in PoolsByLang)
            {
                int count = 0;
                foreach (List<VoiceEntry> list in lang.Value.Values)
                {
                    count += list.Count;
                }

                summary.Add($"{lang.Key}={count}");
            }

            GD.Print($"SiChar: voice loaded by lang: {string.Join(", ", summary)}; current={CurrentLang}");
        }
        catch (Exception e)
        {
            GD.PushWarning($"SiChar: voice load failed: {e.Message}");
        }
    }

    private static void LoadFolder(string dir, string lang, string pattern = "*.wav")
    {
        if (!PoolsByLang.TryGetValue(lang, out Dictionary<string, List<VoiceEntry>>? pools))
        {
            pools = new Dictionary<string, List<VoiceEntry>>(StringComparer.OrdinalIgnoreCase);
            PoolsByLang[lang] = pools;
        }

        foreach (string file in Directory.GetFiles(dir, pattern))
        {
            string stem = Path.GetFileNameWithoutExtension(file);
            int cut = stem.LastIndexOf('_');
            if (cut <= 0)
            {
                continue;
            }

            AudioStreamWav? stream = AudioStreamWav.LoadFromFile(file);
            if (stream == null)
            {
                continue;
            }

            string key = stem.Substring(0, cut);
            if (!pools.TryGetValue(key, out List<VoiceEntry>? list))
            {
                list = new List<VoiceEntry>();
                pools[key] = list;
            }

            list.Add(new VoiceEntry(stream, stem));
        }
    }

    private static Dictionary<string, List<VoiceEntry>>? CurrentPools()
    {
        if (PoolsByLang.TryGetValue(CurrentLang, out Dictionary<string, List<VoiceEntry>>? pools))
        {
            return pools;
        }

        return PoolsByLang.TryGetValue("cn", out Dictionary<string, List<VoiceEntry>>? cn) ? cn : null;
    }

    internal static void OnAttackCardPlayed(int tier, string cardName)
    {
        if (!_config.EnableVoice)
        {
            Log($"skip reason=voice-disabled card={cardName}");
            return;
        }

        if (!Roll(_config.AttackVoiceChance))
        {
            Log($"skip reason=chance({_config.AttackVoiceChance:P0}) card={cardName}");
            return;
        }

        string[] keys = tier switch
        {
            2 => new[] { "ult" },
            1 => new[] { "combo", "skill_1", "skill_2", "heavy" },
            _ => new[] { "attack_1", "attack_2", "attack_3", "attack_4", "attack_5" },
        };

        PlayFrom(keys, $"AttackCard tier={tier} card={cardName}", "attack");
    }

    /// <summary>选人界面点击祀：播一句「选人语音」（assets3d/voice/cn/select_*.wav）。</summary>
    internal static void OnCharacterSelected()
    {
        if (!_config.EnableVoice)
        {
            return;
        }

        PlayFrom(new[] { "select" }, "Select", "select");
    }

    internal static void OnHurt()
    {
        if (!_config.EnableVoice || !Roll(_config.HurtVoiceChance))
        {
            Log("skip reason=hurt-chance/disabled");
            return;
        }

        if (ProtectedByAttack("Hurt"))
        {
            return;
        }

        PlayFrom(new[] { "hurt" }, "Hurt", "hurt");
    }

    /// <summary>攻击语音刚开始时，受击/施法不要打断它。</summary>
    private static bool ProtectedByAttack(string incoming)
    {
        if (_playingKind != "attack" || _player == null || !GodotObject.IsInstanceValid(_player) || !_player.Playing)
        {
            return false;
        }

        ulong elapsed = Time.GetTicksMsec() - _playStartMs;
        if (elapsed >= (ulong)Math.Max(0, _config.VoiceProtectMs))
        {
            return false;
        }

        Log($"skip reason=attack-protected({elapsed}ms) incoming={incoming}");
        return true;
    }

    private static void PlayFrom(string[] keys, string reason, string kind)
    {
        Dictionary<string, List<VoiceEntry>>? pools = CurrentPools();
        if (pools == null)
        {
            GD.PushWarning($"SiChar: voice pools empty (lang={CurrentLang}) for {reason}");
            return;
        }

        List<VoiceEntry> available = new List<VoiceEntry>();
        List<string> usedKeys = new List<string>();
        foreach (string key in keys)
        {
            if (pools.TryGetValue(key, out List<VoiceEntry>? list) && list.Count > 0)
            {
                available.AddRange(list);
                usedKeys.Add($"{key}({list.Count})");
            }
        }

        if (available.Count == 0)
        {
            GD.PushWarning($"SiChar: voice pool EMPTY for {reason}; lang={CurrentLang} wanted=[{string.Join(",", keys)}] have=[{string.Join(",", pools.Keys)}]");
            return;
        }

        VoiceEntry entry = available[(int)(GD.Randi() % (uint)available.Count)];
        AudioStreamPlayer? player = EnsurePlayer();
        if (player == null)
        {
            GD.PushWarning($"SiChar: voice player unavailable for {reason}");
            return;
        }

        player.VolumeDb = Mathf.LinearToDb(Mathf.Clamp(_config.VoiceVolume, 0f, 2f) * Gain(entry.File));
        player.Stream = entry.Stream;
        player.Play();

        _playingKind = kind;
        _playStartMs = Time.GetTicksMsec();

        Log($"{reason} lang={CurrentLang} pool=[{string.Join(",", usedKeys)}] file={entry.File}.wav db={player.VolumeDb:F1} t={_playStartMs}");
    }

    private static float Gain(string file)
    {
        if (file.StartsWith("heavy", StringComparison.OrdinalIgnoreCase))
        {
            return 0.9f;
        }

        if (file.StartsWith("hurt", StringComparison.OrdinalIgnoreCase))
        {
            return 0.55f;
        }

        return 0.7f;
    }

    private static void Log(string message)
    {
        if (_config.VoiceDebugLog)
        {
            GD.Print($"SiChar[voice] {message}");
        }
    }

    private static AudioStreamPlayer? EnsurePlayer()
    {
        if (_player != null && GodotObject.IsInstanceValid(_player))
        {
            return _player;
        }

        if (Engine.GetMainLoop() is not SceneTree tree || tree.Root == null)
        {
            return null;
        }

        _player = new AudioStreamPlayer
        {
            Name = "SiCharVoice",
            ProcessMode = Node.ProcessModeEnum.Always,
        };

        tree.Root.AddChild(_player);
        return _player;
    }

    private static bool Roll(float chance)
    {
        return chance >= 1f || (chance > 0f && GD.Randf() < chance);
    }
}
