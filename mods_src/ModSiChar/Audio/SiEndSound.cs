using System;
using BaseLib.Audio;
using Godot;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes;

namespace SiChar.Audio;

/// <summary>
/// 结算语音：通关 4 段、战败 2 段，每次随机抽一段。
/// 走 BaseLib 的 ModAudio（Sfx 总线，跟随设置里的音效音量），资源在 res://SiChar/sfx/*.mp3，
/// 换音只需覆盖同名文件；增删段数改下面两个数组即可。
/// 随机用 System.Random 而不是局内 Rng —— 局内 Rng 是对局确定性的一部分，插在这里会扰动种子。
/// 任何一步失败都静默降级，音效缺失不该让结算界面炸。
/// </summary>
public static class SiEndSound
{
    private const string SfxRoot = "res://SiChar/sfx/";

    private static readonly string[] VictoryClips =
    {
        "victory_01.mp3",
        "victory_02.mp3",
        "victory_03.mp3",
        "victory_04.mp3",
    };

    private static readonly string[] DefeatClips =
    {
        "defeat_01.mp3",
        "defeat_02.mp3",
    };

    private static readonly Random Rng = new Random();

    public static void PlayVictory()
    {
        Play(Pick(VictoryClips), "victory");
    }

    public static void PlayDefeat()
    {
        Play(Pick(DefeatClips), "defeat");
    }

    private static string Pick(string[] clips)
    {
        return clips[Rng.Next(clips.Length)];
    }

    private static void Play(string file, string tag)
    {
        try
        {
            string path = SfxRoot + file;
            if (!ResourceLoader.Exists(path))
            {
                Log.Warn("[SiChar][SFX] missing " + path);
                return;
            }

            Node? host = (Node?)NRun.Instance ?? NGame.Instance;
            if (host == null)
            {
                Log.Warn("[SiChar][SFX] no host node, skip " + tag);
                return;
            }

            ModAudio.PlaySound(new ModSound(path, ModAudio.SoundType.Sfx), targetNode: host);
            Log.Info("[SiChar][SFX] played " + tag + " / " + file);
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][SFX] play failed (" + tag + "): " + e.Message);
        }
    }
}

