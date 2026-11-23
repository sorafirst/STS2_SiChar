using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Logging;

namespace SiChar.Audio;

/// <summary>
/// Boss 战两段式 BGM：开战放一阶段曲，探测到第二阶段就切二阶段曲，每场只切一次。
/// 探测点由 BossPhaseMusicPatches 挂在血量变化 / 生物移除 / 玩家结束回合三处。
/// </summary>
public static class SiBossPhaseMusic
{
    private const string Phase1Track = "boss_p1.ogg";
    private const string Phase2Track = "boss.ogg";

    private static ICombatState? _state;
    private static bool _armed;
    private static bool _switched;

    public static string BossStartTrack => Phase1Track;

    /// <summary>战斗开始（由 MusicPatches 在 SetUpCombat 时调用）。</summary>
    public static void Begin(ICombatState? state, bool isBossRoom)
    {
        _state = state;
        _armed = isBossRoom;
        _switched = false;
        SiBossPhase.Reset();
    }

    public static void Reset()
    {
        _armed = false;
        _switched = false;
        _state = null;
    }

    private static ulong _lastTickMs;

    /// <summary>
    /// 每帧兜底探测（节流 0.4s）。只靠那三个钩子的话，某些 boss（召唤 / 变身 / 靠 power 计数的）
    /// 可能在血量钩子之外进入二阶段，导致「二阶段 BGM 不出来」。
    /// </summary>
    public static void Tick()
    {
        if (!_armed || _switched || _state == null)
        {
            return;
        }

        ulong now = Time.GetTicksMsec();
        if (now - _lastTickMs < 400)
        {
            return;
        }

        _lastTickMs = now;
        Evaluate();
    }

    /// <summary>三处钩子共用的求值：幂等、无异常外溢。</summary>
    public static void Evaluate()
    {
        if (!_armed || _switched || _state == null)
        {
            return;
        }

        if (SiBossPhase.Detect(_state) < 2)
        {
            return;
        }

        _switched = true;
        Log.Info("[SiChar][BGM] boss phase 2 detected, switching to " + Phase2Track);
        // 切曲给一段更短的淡变（0.7s）：一阶段曲还在淡出，用默认 2s 会让二阶段前半段几乎听不见。
        SiMusicController.Play(Phase2Track, 0.7f);
    }
}
