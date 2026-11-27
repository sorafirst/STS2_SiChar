using System.Collections.Generic;
using System.Reflection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;

namespace SiChar.Audio;

/// <summary>
/// 12 个 boss 的二阶段判定，逐条按需求指定：
///   仪式兽 CeremonialBeast    → 到达眩晕血量阈值（IsInSecondPhase）
///   乐加维林族母 Lagavulin    → 苏醒（IsAwake）
///   瀑布巨兽 WaterfallGiant   → 血量降到一半
///   实验体 TestSubject        → 第二次形态（MaxHp 100 → 200）
///   女王 Queen                → 火炬头聚合体死亡
///   帝皇蟹 KaiserCrab         → 一条手臂（Crusher / Rocket）死亡
///   知识恶魔 KnowledgeDemon   → 第二次给玩家施加负面（_curseOfKnowledgeCounter ≥ 2）
///   永世沙漏 Aeonglass        → 血量降到一半
///   灵魂异鱼 SoulFysh         → 血量降到一半
///   无厌沙虫 TheInsatiable    → 血量降到一半
///   同族小队 TheKin           → 爪牙（KinFollower）全部死亡
///   墨影幻灵 Vantom           → 滑溜（SlipperyPower）全部破除
/// 本家没有统一阶段接口，所以「死亡 / 破除 / 全灭」类判定都要先记住现象存在过
/// （_sawXxx），否则战斗刚开始、power 还没挂上时会被误判成已进入二阶段。
/// </summary>
public static class SiBossPhase
{
    private const decimal TestSubjectPhase2Hp = 150m;

    private static bool _sawAmalgam;
    private static bool _sawBothArms;
    private static bool _sawSlippery;
    private static bool _sawFollower;
    private static FieldInfo? _curseCounterField;

    public static void Reset()
    {
        _sawAmalgam = false;
        _sawBothArms = false;
        _sawSlippery = false;
        _sawFollower = false;
    }

    /// <summary>返回 1 或 2。除了记忆「见过什么」之外无副作用，可高频调用。</summary>
    public static int Detect(ICombatState? state)
    {
        if (state == null)
        {
            return 1;
        }

        IReadOnlyList<Creature> creatures = state.Creatures;
        int livingArms = 0;
        int livingFollowers = 0;
        bool amalgamDead = false;
        bool slipperyBroken = false;
        int phase = 1;

        for (int i = 0; i < creatures.Count; i++)
        {
            Creature creature = creatures[i];
            decimal halfHp = creature.MaxHp / 2m;
            bool atHalf = creature.MaxHp > 0m && creature.CurrentHp <= halfHp;

            switch (creature.Monster)
            {
                case CeremonialBeast beast when beast.IsInSecondPhase:
                    phase = 2;
                    break;
                case LagavulinMatriarch matriarch when matriarch.IsAwake:
                    phase = 2;
                    break;
                case WaterfallGiant when atHalf:
                    phase = 2;
                    break;
                case TestSubject when creature.MaxHp >= TestSubjectPhase2Hp:
                    phase = 2;
                    break;
                case TorchHeadAmalgam:
                    if (creature.IsAlive)
                    {
                        _sawAmalgam = true;
                    }
                    else if (_sawAmalgam)
                    {
                        amalgamDead = true;
                    }
                    break;
                case Crusher:
                case Rocket:
                    if (creature.IsAlive)
                    {
                        livingArms++;
                    }
                    break;
                case KnowledgeDemon demon when CurseCount(demon) >= 2:
                    phase = 2;
                    break;
                case Aeonglass when atHalf:
                case SoulFysh when atHalf:
                case TheInsatiable when atHalf:
                    phase = 2;
                    break;
                case KinFollower:
                    if (creature.IsAlive)
                    {
                        livingFollowers++;
                        _sawFollower = true;
                    }
                    break;
                case Vantom vantom:
                    if (vantom.Creature.HasPower<SlipperyPower>())
                    {
                        _sawSlippery = true;
                    }
                    else if (_sawSlippery)
                    {
                        slipperyBroken = true;
                    }
                    break;
            }
        }

        if (livingArms >= 2)
        {
            _sawBothArms = true;
        }

        if (phase >= 2 || amalgamDead || slipperyBroken)
        {
            return 2;
        }

        // 帝皇蟹：先确认两只手臂都在场过，再判断是否只剩一条。
        if (_sawBothArms && livingArms == 1)
        {
            return 2;
        }

        // 同族小队：爪牙全部死亡（出现过至少一只，且现在一只不剩）。
        if (_sawFollower && livingFollowers == 0)
        {
            return 2;
        }

        return 1;
    }

    /// <summary>知识恶魔的私有计数 _curseOfKnowledgeCounter：每次「诅咒知识」给玩家负面后 +1。</summary>
    private static int CurseCount(KnowledgeDemon demon)
    {
        _curseCounterField ??= typeof(KnowledgeDemon).GetField(
            "_curseOfKnowledgeCounter", BindingFlags.Instance | BindingFlags.NonPublic);
        return _curseCounterField?.GetValue(demon) is int value ? value : 0;
    }
}
