using BaseLib.Abstracts;
using BaseLib.Patches.Localization;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 「化物」在场上那一半。分成三段数值：
///   InitialStacks —— 打出时按卡牌局外阶位预置的层数（1 阶 0 层 / 2 阶 1 层 / 3 阶 2 层）；
///   Stacks        —— 场内加速牌叠上去的部分（点睛之笔 / 泼墨成雨 / 画中争锋）；
///   BaseValue     —— 卡牌升级后的基础值（存禄 2→3、用奇 1→2、行度 1→2、解燥 0→3）。
/// 引擎只给一个 Amount，所以让它承载 1（存在位）+ Initial + Stacks；
/// 总层数 = Amount - 1，加速层 = Amount - 1 - InitialStacks。所有阈值判定统一走 TotalStacks。
/// </summary>
public abstract class SiMinionPower : CustomPowerModel, IAddDumbVariablesToPowerDescription
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>打出瞬间按局外阶位预置的层数，本场不变。</summary>
    public int InitialStacks { get; private set; }

    /// <summary>升级抬起来的基础值；未升级时是 1 / 2 / 0。多张同名卡叠在一起取较大值。</summary>
    [SavedProperty]
    public int BaseValue { get; private set; } = 1;

    /// <summary>
    /// 层数唯一真相是这里的 Stacks（存档字段），不再寄存在引擎的 Amount 里。
    /// 原因：Amount 会被引擎的叠加 / 归一化 / 存档重建改写，一旦它承载效果数值，
    /// 第二张同名卡或一次读档就可能把效果算掉。Amount 现在恒为 1，只表示「这个能力在场」。
    /// </summary>
    [SavedProperty]
    public int Stacks { get; private set; }

    /// <summary>阈值判定看的唯一数值。</summary>
    public int TotalStacks => Stacks;

    /// <summary>状态栏图标上的数字（NPower.cs:116 只在 StackType == Counter 时绘制）。</summary>
    public override int DisplayAmount => Stacks;

    public bool AtLeast(int threshold) => Stacks >= threshold;

    /// <summary>卡面 / 悬停里那个会随层数变化的数值，由子类给。</summary>
    protected virtual int ValueForDescription => 0;

    /// <summary>
    /// 悬停文本里的三个数字每次渲染都现取，不用 DynamicVars ——
    /// 读档时不会再走一次 SeedInitialStacks，依赖缓存的变量会一直是 0。
    /// BaseLib 的 IAddDumbVariablesToPowerDescription 正好在 DynamicVars 之前执行。
    /// </summary>
    public void AddDumbVariablesToPowerDescription(LocString description)
    {
        Log.Info($"[SiChar] tip {Id?.Entry} stacks={Stacks} base={BaseValue} value={ValueForDescription} smartKey={SmartDescriptionLocKey} exists={LocString.Exists("powers", SmartDescriptionLocKey)} amount={Amount}");
        description.Add("Sn", Stacks.ToString());
        description.Add("Bv", BaseValue.ToString());
        description.Add("Vv", ValueForDescription.ToString());
    }

    /// <summary>按当前层数挑一档 smartDescription，让描述只讲已点亮的效果。</summary>
    protected override string SmartDescriptionLocKey => Id.Entry + ".smartDescription" + StageSuffix;

    private string StageSuffix => Stacks >= 10 ? ".t10" : Stacks >= 6 ? ".t6" : Stacks >= 3 ? ".t3" : string.Empty;

    /// <summary>
    /// 该化物当前拿到的局外加速红利（0 / 1）。存成数字而不是卡牌引用：
    /// 读档后卡牌实例可能换过，只有数字能稳定复原。
    /// 多张同名卡先后打出时取较大值。
    /// </summary>
    [SavedProperty]
    public int BonusPerAccel { get; private set; }

    /// <summary>打出这个化物的那张卡报上自己的局外红利，取较大值。</summary>
    public void RememberBonus(int bonus)
    {
        if (bonus > BonusPerAccel)
        {
            BonusPerAccel = bonus;
        }
    }

    /// <summary>
    /// 加速牌实际要加的层数 = 卡面值 + 局外红利。
    /// 只有该化物已经到 3 阶（RunProgress ≥ 6）时红利才生效，取的是它自己那张卡的加成。
    /// </summary>
    public int WithBonus(int baseAmount) => baseAmount + BonusPerAccel;

    /// <summary>加速牌加层。</summary>
    public void AddStacks(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Stacks += amount;
        Log.Info($"[SiChar] addStacks +{amount} -> {Stacks} ({GetType().Name})");
        InvokeDisplayAmountChanged();
        Flash();

        // 同气连枝：加速牌给层数时派发一次（自己给自己加层也会进这里，由锁挡住递归）。
        SiSymbiosisPower.Notify(Owner, this);
    }

    /// <summary>移花接木：把层数转走。夹到 0 为止，不删能力（0 层 = 未点亮任何档）。</summary>
    public void RemoveStacks(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        int removed = System.Math.Min(amount, Stacks);
        if (removed <= 0)
        {
            return;
        }

        Stacks -= removed;
        Log.Info($"[SiChar] removeStacks -{removed} -> {Stacks} ({GetType().Name})");
        InvokeDisplayAmountChanged();
        Flash();
    }

    /// <summary>
    /// 打出时结算：新建的能力只吃局外预置层数；
    /// 已经有一张同名牌在场时，重打一张按「预置层数 + 1」叠上去 ——
    /// 否则 1 阶重打等于什么都没发生，玩家会以为卡坏了。
    /// 升级值取较大者，2 阶以后重打不会把升级的基础值降回去。
    /// </summary>
    public void SeedStacks(int gainStacks, int baseValue, int acceleratorBonus)
    {
        int gain = System.Math.Max(0, gainStacks);
        Log.Info($"[SiChar] seed {GetType().Name} gain={gain} bonus={acceleratorBonus} base={baseValue} stacksBefore={Stacks}");
        BaseValue = System.Math.Max(BaseValue, baseValue);
        if (acceleratorBonus > BonusPerAccel)
        {
            BonusPerAccel = acceleratorBonus;
        }
        if (gain > 0)
        {
            Stacks += gain;
            InvokeDisplayAmountChanged();
            Flash();
        }

        Log.Info($"[SiChar] seedDone {GetType().Name} stacks={Stacks} display={DisplayAmount} amount={Amount}");
    }

    protected static IReadOnlyList<Creature> AliveEnemies(Creature owner)
    {
        IReadOnlyList<Creature> enemies = owner?.CombatState?.HittableEnemies;
        return enemies == null ? System.Array.Empty<Creature>() : enemies.Where(e => e.IsAlive).ToList();
    }
}

/// <summary>
/// 「最新打出的化物」登记表：点睛之笔只会命中最后一个上场的 Power。
/// 键是 Player，所以多人 / 重开一局都不会串号；条目在 Power 离场后自动失效。
/// </summary>
public static class SiMinionRegistry
{
    private static readonly Dictionary<Player, SiMinionPower> LastPlayed = new();

    public static void Register(Player player, SiMinionPower power)
    {
        if (player == null || power == null) return;
        LastPlayed[player] = power;
    }

    /// <summary>
    /// 取最后一个仍在场的化物。
    /// 注册表是纯内存的，读档 / 重进战斗后为空，此时回退到能力列表——
    /// 列表顺序就是挂载顺序，末尾即最近一次打出（含读档恢复的那些）。
    /// </summary>
    public static SiMinionPower GetLast(Player player)
    {
        if (player?.Creature == null) return null;
        Creature creature = player.Creature;
        if (LastPlayed.TryGetValue(player, out SiMinionPower power)
            && power != null
            && power.Owner == creature
            && creature.Powers.Contains(power))
        {
            return power;
        }
        return creature.Powers.OfType<SiMinionPower>().LastOrDefault();
    }

    /// <summary>场上所有化物，按上手顺序。</summary>
    public static List<SiMinionPower> All(Player player)
    {
        if (player?.Creature == null) return new List<SiMinionPower>();
        return player.Creature.Powers.OfType<SiMinionPower>().ToList();
    }
}
