using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rooms;
using SiChar.Audio;
using SiChar.Characters;

namespace SiChar.Patches;

/// <summary>
/// 三处挂点，构成 BGM 的完整生命周期：开战按房间类型选曲、战斗结束退曲、房间切换时补压原版。
///
/// 选曲表：
///   Monster（含事件触发的小怪战）→ battle.ogg / battle_piano.ogg 各 50%，每场单独掷一次
///   Elite → elite.ogg（祀_守心枢）
///   Boss  → boss_p1.ogg（祀_着新墨，一阶段）；侦察到第二阶段后由 SiBossPhaseMusic 切 boss.ogg（祀EP_何处山海万象生）
/// 判据只有一个：本场战斗里有祀出战。多人同角色时也只进一次（Play 幂等）。
/// </summary>
[HarmonyPatch(typeof(CombatManager), "SetUpCombat")]
public static class SiCombatMusicStartPatch
{
    private const string NormalTrack = "battle.ogg";
    private const string NormalTrackAlt = "battle_piano.ogg";
    private const string EliteTrack = "elite.ogg";
    private const string BossTrack = "boss_p1.ogg";

    public static void Postfix(CombatState state)
    {
        if (state == null || state.Players == null)
        {
            return;
        }

        if (!HasSiPlayer(state))
        {
            return;
        }

        SiMusicController.Play(PickTrack(state));

        // Boss 战两段式 BGM 的上膛：只有 boss 房才武装阶段探测。
        SiBossPhaseMusic.Begin(state, PickRoomType(state) == RoomType.Boss);
    }

    /// <summary>
    /// 只管本地玩家自己。多人局里别人选祀、我选别的角色时我的客户端不该响，反之也一样。
    /// </summary>
    private static bool HasSiPlayer(CombatState state)
    {
        Player? me = LocalContext.GetMe(state);
        return me != null && me.Character is SiCharacter;
    }

    private static RoomType PickRoomType(CombatState state)
    {
        try
        {
            if (state.RunState != null && state.RunState.CurrentRoom is CombatRoom room)
            {
                return room.RoomType;
            }
        }
        catch
        {
            // 房间里可能还没有 Encounter（RoomType 走 Encounter.RoomType）：当成普通战。
        }
        return RoomType.Monster;
    }

    private static string PickTrack(CombatState state)
    {
        RoomType roomType = RoomType.Monster;
        try
        {
            if (state.RunState != null && state.RunState.CurrentRoom is CombatRoom room)
            {
                roomType = room.RoomType;
            }
        }
        catch
        {
            // 房间里可能还没有 Encounter（RoomType 走 Encounter.RoomType）：当成普通战，别把音乐拖崩。
        }

        switch (roomType)
        {
            case RoomType.Boss:
                return BossTrack;
            case RoomType.Elite:
                return EliteTrack;
            default:
                // 普通战两首轮换，每场掷一次；同队多祀也只有一个结果（Play 幂等）。
                return (Rng.Chaotic.NextDouble() < 0.5) ? NormalTrack : NormalTrackAlt;
        }
    }
}

[HarmonyPatch(typeof(CombatRoom), "OnCombatEnded")]
public static class SiCombatMusicStopPatch
{
    public static void Postfix()
    {
        SiMusicController.Stop();
        SiBossPhaseMusic.Reset();
    }
}

/// <summary>
/// NRunMusicController 在房间切换、精英/Boss 变奏时会重新下发 FMOD 曲子和音量，
/// 我方曲子还在播就再压一次，不然原版 BGM 会从底下浮上来。
/// </summary>
[HarmonyPatch(typeof(NRunMusicController), "UpdateMusic")]
public static class SiCombatMusicDuckPatch
{
    public static void Postfix()
    {
        SiMusicController.ReassertDuck();
    }
}
