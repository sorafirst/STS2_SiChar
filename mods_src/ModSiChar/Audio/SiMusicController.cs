using System;
using BaseLib.Audio;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;

namespace SiChar.Audio;

/// <summary>
/// 祀的自播 BGM。不碰 FMOD：曲子交给 BaseLib 的 ModAudio 播（Master 总线、跟随设置里的 BGM 音量），
/// 同时把 FMOD 那一路的 BGM 音量压到 0；离场时还原成设置值。
///
/// 为什么不是 Node 子类：本工程是纯 Microsoft.NET.Sdk（没有 Godot 源生成器），
/// 自定义 Node 子类不会被引擎当脚本实例化，_Ready/_ExitTree 这类虚方法不保证被调用。
/// 所以这里用静态状态 + 引擎原生 Tween，生命周期靠 player.TreeExiting 兜底。
///
/// 播放器归 ModAudio 的池所有：只能 Stop + RemoveChildSafely 还回去，
/// QueueFree 会让池里留下已释放实例，下次取用直接炸。
///
/// 三条不变量：幂等（同一首在播直接返回）、可恢复（任何退出路径都把 FMOD 音量还回去）、
/// 不抢原版（只在祀出战时介入）。
/// </summary>
public static class SiMusicController
{
    private const string MusicRoot = "res://SiChar/music/";

    /// <summary>相对设置里「音乐」音量的比例。0.3 = 三成，仍随玩家的音量设置缩放。</summary>
    private const float VolumeScale = Config.SiCharConfig.BaseScale;

    /// <summary>淡入 / 退场淡出时长（秒）。</summary>
    private const float FadeSeconds = 2f;

    /// <summary>换曲时先淡出旧曲的时长（用户要求与淡入一致：2 秒）。</summary>
    private const float SwitchFadeSeconds = 2f;

    private const float SilentDb = -60f;
    private const float MinGain = 0.0001f;
    private const string PlayerName = "SiBgmPlayer";

    // 原版 BGM：只压音量，绝不动曲目与 bank（StopMusic 会 UnloadActBanks，下一次 LoadActBank 直接崩）。

    private static AudioStreamPlayer _player;
    private static Tween _musicTween;
    private static Tween _duckTween;
    private static string _current;

    private static ulong _lastDuckMs;

    /// <summary>正在淡出、淡完就该还给池子的旧播放器（换曲用）。</summary>
    private static AudioStreamPlayer _fadingOut;

    /// <summary>换曲代次：淡出期间又被 Play/Stop 打断时，用来作废迟到的启动回调。</summary>
    private static int _gen;

    private static ulong _lastVolLogMs;

    public static bool IsPlaying => _current != null;

    public static void Play(string file, float fadeOverride = -1f)
    {
        // 模组设置里关掉 BGM：不接管音乐，原版 BGM 保持原样。
        if (!Config.SiCharConfig.BgmEnabled)
        {
            if (_current != null)
            {
                Stop();
            }

            Log.Info("[SiChar][BGM] disabled in mod config, skip " + file);
            return;
        }

        float fadeIn = fadeOverride > 0f ? fadeOverride : FadeSeconds;
        string path = MusicRoot + file;

        if (_current == path && IsLive(_player) && _player.IsPlaying())
        {
            return;
        }

        int gen = ++_gen;

        // 换曲：先把当前曲淡出，淡完再启动新曲 —— 两首不重叠，也就不会出现
        // 「池里两个节点、复用节点没触发 TreeEntered、新曲静音」（Boss 二阶段踩过）。
        if (_current != null && IsLive(_player))
        {
            AudioStreamPlayer outgoing = _player;
            _player = null;
            _current = null;
            KillMusicTween();
            outgoing.TreeExiting -= RestoreFromPlayerExit;
            _fadingOut = outgoing;
            Log.Info("[SiChar][BGM] fading out before " + file);

            Node switchHost = Host();
            if (switchHost == null)
            {
                Release(outgoing);
                _fadingOut = null;
                StartTrack(path, file, fadeIn);
                return;
            }

            Tween outTween = switchHost.CreateTween();
            FadeVolume(outTween, outgoing, CurrentGain(outgoing), 0f, SwitchFadeSeconds);
            outTween.TweenCallback(Callable.From(() =>
            {
                Release(outgoing);
                if (_fadingOut == outgoing)
                {
                    _fadingOut = null;
                }

                // 淡出期间又被换曲 / Stop 打断：这次启动作废。
                if (gen != _gen)
                {
                    return;
                }

                StartTrack(path, file, fadeIn);
            }));
            return;
        }

        StopImmediately();
        StartTrack(path, file, fadeIn);
    }

    private static Node Host()
    {
        return (NRun.Instance != null) ? (Node)NRun.Instance : (Node)NGame.Instance;
    }

    /// <summary>真正起播一条曲子：取播放器、设循环、从静音淡入到目标音量。</summary>
    private static void StartTrack(string path, string file, float fadeIn)
    {
        Node host = Host();
        if (host == null)
        {
            Log.Warn("[SiChar][BGM] no host node (NRun/NGame null), skip " + file);
            return;
        }

        // volumeMult 交给 ModAudio：它会把这条曲子的音量记进 VolumeModDb，
        // 玩家之后在设置里拖「音乐」滑块时 UpdateVolumes 仍按三成缩放，而不是把音量推回 100%。
        AudioStreamPlayer player = ModAudio.PlaySound(
            new ModSound(path, ModAudio.SoundType.Music),
            volumeMult: VolumeScale,
            targetNode: host);
        if (!IsLive(player))
        {
            // 主音量 0 / BGM 音量 < 0 / 资源缺失都会走到这里：安静降级，不抛。
            Log.Warn("[SiChar][BGM] ModAudio returned no player for " + path);
            _current = null;
            // 我方这条没播起来，原版 BGM 就不能继续压着了。
            SetGameBgmVolume(ConfiguredBgmVolume());
            return;
        }

        // 战斗音乐必须无缝循环，否则一曲终了整场静音。BaseLib 不管这件事。
        if (player.Stream is AudioStreamOggVorbis ogg)
        {
            ogg.Loop = true;
        }
        else if (player.Stream is AudioStreamMP3 mp3)
        {
            mp3.Loop = true;
        }

        player.Name = PlayerName;
        _player = player;
        _current = path;
        player.TreeExiting += RestoreFromPlayerExit;

        player.VolumeDb = SilentDb;

        // BaseLib 只在节点进入场景树（TreeEntered）时 player.Play(0f)；
        // 池里复用的节点如果没能再进一次树，就永远不会开始播放 —— 显式补一次。
        if (!player.IsPlaying())
        {
            player.Play(0f);
        }

        _musicTween = host.CreateTween();
        FadeVolume(_musicTween, player, 0f, TargetGain(), fadeIn);

        // 诊断：确认三成音量真的落到了这条曲子上（设置值 × VolumeScale → dB）。
        Log.Info($"[SiChar][BGM] volume cfg={ConfiguredBgmVolume():F2} targetGain={TargetGain():F3} targetDb={Mathf.LinearToDb(TargetGain()):F1}");

        _duckTween = host.CreateTween();
        _duckTween.TweenMethod(Callable.From<float>(SetGameBgmVolume), ConfiguredBgmVolume(), 0f, FadeSeconds);

        Log.Info("[SiChar][BGM] playing " + file);
    }

    public static void Stop()
    {
        // 作废挂起的「淡出后启动」，并把正在淡出的旧播放器收回。
        _gen++;

        AudioStreamPlayer pending = _fadingOut;
        _fadingOut = null;
        if (IsLive(pending))
        {
            Release(pending);
        }

        if (_current == null)
        {
            return;
        }

        _current = null;
        KillTweens();

        AudioStreamPlayer player = _player;
        _player = null;

        float restore = ConfiguredBgmVolume();
        if (IsLive(player))
        {
            player.TreeExiting -= RestoreFromPlayerExit;
        }

        Node host = IsLive(player) ? (player.GetParent() ?? (Node)NGame.Instance) : (Node)NGame.Instance;

        if (host != null)
        {
            if (IsLive(player))
            {
                FadeOutAndRelease(player);
            }

            _duckTween = host.CreateTween();
            _duckTween.TweenMethod(Callable.From<float>(SetGameBgmVolume), 0f, restore, FadeSeconds);
        }
        else
        {
            Release(player);
            SetGameBgmVolume(restore);
        }

        Log.Info("[SiChar][BGM] stopping");
    }

    /// <summary>NRunMusicController 房间切换/精英变奏时会重下 FMOD 曲目与音量，我方还在播就再压一次音量。</summary>
    public static void ReassertDuck()
    {
        if (_current != null)
        {
            SetGameBgmVolume(0f);
        }
    }

    /// <summary>
    /// 每帧（节流 0.2s）把原版 BGM 的音量重新压回 0。
    /// 游戏在房间切换、设置刷新（NGame.cs 里 AudioManager.SetBgmVol(settings.VolumeBgm)）时会把它推回去，
    /// 只靠 UpdateMusic 后缀补一次不够 —— 那正是「双 BGM」的来路。
    /// 注意：这里只调音量，绝不动曲目与 bank —— NRunMusicController.StopMusic() 会 UnloadActBanks()，
    /// 下一次进房间的 LoadActBank 会拿已卸载的 bank 起播，原生层直接崩（已踩过两次）。
    /// </summary>
    public static void TickDuck()
    {
        if (TestMode.IsOn)
        {
            return;
        }

        ulong now = Time.GetTicksMsec();
        if (now - _lastDuckMs < 200)
        {
            return;
        }

        _lastDuckMs = now;

        // 模组设置里关掉了 BGM：收掉我方曲子，并把原版音量还回去（不再压着它）。
        if (!Config.SiCharConfig.BgmEnabled)
        {
            if (_current != null)
            {
                Stop();
            }

            return;
        }

        if (_current == null)
        {
            return;
        }

        SetGameBgmVolume(0f);

        // 音量滑块改动：淡变结束后立刻对齐到新的目标增益（不需要重新开播）。
        AudioStreamPlayer player = _player;
        if (IsLive(player) && (_musicTween == null || !GodotObject.IsInstanceValid(_musicTween) || !_musicTween.IsRunning()))
        {
            float target = TargetGain();
            if (Mathf.Abs(CurrentGain(player!) - target) > 0.005f)
            {
                SetGain(player!, target);
            }
        }

        if (now - _lastVolLogMs >= 2000)
        {
            _lastVolLogMs = now;
            Log.Info($"[SiChar][BGM] vol now={(IsLive(player) ? player!.VolumeDb : -99f):F1} target={Mathf.LinearToDb(TargetGain()):F1} gameBgm={(NAudioManager.Instance != null ? 1 : 0)} cfg={Config.SiCharConfig.BgmVolume}%");
        }
    }

    /// <summary>我方曲子换曲/中止时立刻收回播放器（不淡出）。</summary>
    private static void StopImmediately()
    {
        KillTweens();

        AudioStreamPlayer fading = _fadingOut;
        _fadingOut = null;
        if (IsLive(fading))
        {
            Release(fading);
        }

        AudioStreamPlayer player = _player;
        _player = null;
        _current = null;

        if (IsLive(player))
        {
            player.TreeExiting -= RestoreFromPlayerExit;
        }

        Release(player);
    }

    /// <summary>淡出到静音再把播放器还给 ModAudio 的池子（只能 Stop + RemoveChildSafely，不能 QueueFree）。</summary>
    private static void FadeOutAndRelease(AudioStreamPlayer player)
    {
        if (!IsLive(player))
        {
            return;
        }

        Node host = player.GetParent() ?? (Node)NGame.Instance;
        if (host == null)
        {
            Release(player);
            return;
        }

        Tween fadeOut = host.CreateTween();
        FadeVolume(fadeOut, player, CurrentGain(player), 0f, FadeSeconds);
        fadeOut.TweenCallback(Callable.From(() => Release(player)));
    }

    private static void Release(AudioStreamPlayer player)
    {
        if (!IsLive(player))
        {
            return;
        }
        player.Stop();
        player.GetParent()?.RemoveChildSafely(player);
    }

    private static void RestoreFromPlayerExit()
    {
        // 节点被拆（退出本局、回主菜单）：我方曲没了，FMOD 音量必须还回去，否则整局静音。
        _player = null;
        _current = null;
        KillTweens();
        SetGameBgmVolume(ConfiguredBgmVolume());
    }

    private static bool IsLive(AudioStreamPlayer player)
    {
        return player != null && GodotObject.IsInstanceValid(player) && !player.IsQueuedForDeletion();
    }

    private static void KillTweens()
    {
        KillMusicTween();
        if (_duckTween != null)
        {
            _duckTween.Kill();
            _duckTween = null;
        }
    }

    private static void KillMusicTween()
    {
        if (_musicTween != null)
        {
            _musicTween.Kill();
            _musicTween = null;
        }
    }

    private static float ConfiguredBgmVolume()
    {
        try
        {
            return Mathf.Clamp(SaveManager.Instance.SettingsSave.VolumeBgm, 0f, 1f);
        }
        catch
        {
            return 0.5f;
        }
    }

    /// <summary>最终增益 = 游戏「音乐」设置 × 模组设置里的 BGM 音量（0-100%）× BaseScale。</summary>
    private static float TargetGain() =>
        Mathf.Clamp(ConfiguredBgmVolume() * Config.SiCharConfig.VolumeFactor, 0f, 1f);

    private static float CurrentGain(AudioStreamPlayer player)
    {
        return IsLive(player) ? Mathf.Clamp(Mathf.DbToLinear(player.VolumeDb), 0f, 1f) : 0f;
    }

    /// <summary>
    /// 按线性增益淡变，而不是直接 TweenProperty("volume_db")。
    /// 分贝是对数刻度：从 -60dB 线性升到 -10dB，前 0.2 秒听感就已经过了一半，结果还是「一下子冒出来」。
    /// 这里在正弦缓动下按振幅插值，音量爬升才真的均匀。
    /// </summary>
    private static void FadeVolume(Tween tween, AudioStreamPlayer player, float fromGain, float toGain, float seconds)
    {
        tween.TweenMethod(Callable.From<float>(gain => SetGain(player, gain)), fromGain, toGain, seconds)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
    }

    private static void SetGain(AudioStreamPlayer player, float gain)
    {
        if (!IsLive(player))
        {
            return;
        }
        // LinearToDb(0) = -∞，Godot 里把 -∞ 赋给 volume_db 会静音但也不好回放，统一夹到 SilentDb。
        player.VolumeDb = (gain <= MinGain) ? SilentDb : Mathf.LinearToDb(gain);
    }

    private static void SetGameBgmVolume(float volume)
    {
        if (TestMode.IsOn)
        {
            return;
        }
        NAudioManager.Instance?.SetBgmVol(Mathf.Clamp(volume, 0f, 1f));
    }
}