using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 「化物」卡共享基类（局外那一半）。
/// 只有 RunProgress 是存档字段：本局每打出一次 +1，跨战斗 / 跨读档保留，新开一局归零。
/// 阶位、初始层数、加速红利都是 RunProgress 的纯函数，不额外存字段 ——
/// 进度挂在卡牌实例上（手牌副本通过 DeckVersion 回写），没有任何全局静态计数。
///
/// 阶位：RunProgress &lt; 3 → 1 阶（初始 0 层）；3–5 → 2 阶（初始 1 层）；≥ 6 → 3 阶（初始 2 层，加速牌 +1 层）。
/// 场内层数由 Power 承载，阈值判定统一走 Power.TotalStacks（3 / 6 / 10）。
///
/// 卡面文字不读本地化里的静态 description（那样只能写“层数≥N：…”的条件句），
/// 而是由 BuildLiveDescription() 按当前层数拼出“只显示已生效效果”的实时文本，
/// 由 SiDescriptionOverride 挂到 BaseLib 的 DescriptionOverrides.CustomizeDescription 上。
/// </summary>
public abstract class SiMinionCard : SiCardModel
{
    private int _runProgress;

    protected SiMinionCard(int baseCost, CardType type, CardRarity rarity, TargetType target)
        : base(baseCost, type, rarity, target)
    {
    }

    /// <summary>本局累计打出次数。写进存档。</summary>
    [SavedProperty]
    public int RunProgress
    {
        get => _runProgress;
        set
        {
            _runProgress = value;
            if (DynamicVars.TryGetValue("Growth", out DynamicVar growthVar))
            {
                growthVar.BaseValue = value;
            }
        }
    }

    /// <summary>局外阶位 1–3。</summary>
    public int Tier => RunProgress >= 6 ? 3 : RunProgress >= 3 ? 2 : 1;

    /// <summary>打出时预置到 Power 上的层数。</summary>
    public int InitialStacks => InitialStacksForTier(Tier);

    /// <summary>加速牌对该化物的额外加层（3 阶才有的局外红利）。</summary>
    public int AcceleratorBonus => AcceleratorBonusForTier(Tier);

    /// <summary>某一阶位对应的预置层数：1 阶 0 / 2 阶 1 / 3 阶 2。</summary>
    public static int InitialStacksForTier(int tier) => tier >= 3 ? 2 : tier == 2 ? 1 : 0;

    /// <summary>某一阶位对应的加速红利：只有 3 阶给 +1。</summary>
    public static int AcceleratorBonusForTier(int tier) => tier >= 3 ? 1 : 0;

    /// <summary>
    /// 场上已经有同名化物时，再打一张按「本卡阶位 + 1」结算：
    ///   1 阶打 → 拿 2 阶属性（+1 层）
    ///   2 阶打 → 拿 3 阶属性（+2 层，且加速牌对它 +1）
    ///   3 阶打 → 封顶，仍按 3 阶给（+2 层，加速 +1）
    /// 阶位取「本次打出之前」的值 —— 这一次打出把卡推进到下一阶，不该连跳两级。
    /// </summary>
    public int ReplayStacks => InitialStacksForTier(System.Math.Min(3, Tier + 1));

    /// <summary>重打时会补上的加速红利（同上，按高一阶算）。</summary>
    public int ReplayAcceleratorBonus => AcceleratorBonusForTier(System.Math.Min(3, Tier + 1));

    /// <summary>卡面与面板共用的三档阈值。</summary>
    public static readonly int[] StackThresholds = { 3, 6, 10 };

    /// <summary>效果基础值（升级会抬它）。打出时随 Power 一起落地，之后不再受卡牌影响。</summary>
    public virtual int EffectBase => 1;

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.Growth, SiKeywords.Huawu };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Growth", RunProgress),
    };

    /// <summary>推进局外进度；手牌实例必须回写 DeckVersion，否则离战即丢。</summary>
    public void AddRunProgress(int amount = 1)
    {
        if (amount <= 0) return;
        RunProgress += amount;
        (DeckVersion as SiMinionCard)?.MirrorRunProgress(RunProgress);
    }

    internal void MirrorRunProgress(int value) => RunProgress = value;

    /// <summary>
    /// 打出时把能力挂到角色身上。
    /// 不能用 PowerCmd.Apply(..., 0m, ...) —— 引擎在 amount == 0 时直接 return，
    /// 能力根本不会进状态栏（这就是“打出存禄没反应”的根因）。
    /// 已经在场时不重复 Apply：否则每次重打都会凭空多出 1 层（存在位会被叠进 Amount）。
    /// </summary>
    protected async Task<(T Power, bool Created)> EnsurePower<T>(PlayerChoiceContext choiceContext) where T : SiMinionPower
    {
        T existing = Owner.Creature.GetPower<T>();
        if (existing != null)
        {
            existing.RememberBonus(AcceleratorBonus);
            return (existing, false);
        }

        T created = await PowerCmd.Apply<T>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        created?.RememberBonus(AcceleratorBonus);
        return (created, true);
    }

    /// <summary>Power 上场后来登记自己，供“最新打出的化物”与“所有化物”使用。</summary>
    public void RememberPower(SiMinionPower power)
    {
        if (Owner != null) SiMinionRegistry.Register(Owner, power);
    }

    // ── 描述 ────────────────────────────────────────────────────────────

    /// <summary>
    /// 当前场上这个化物的总层数；未上场时为 0。
    /// 卡牌库 / 图鉴渲染的是 canonical 模板，此时访问 Owner 会抛 CanonicalModelException，
    /// 所以这里必须吞掉异常退回 0，否则整个卡牌库会因为一条描述直接渲染失败（表现为空白格）。
    /// </summary>
    protected int LiveStacks => SafeLivePower()?.TotalStacks ?? 0;

    /// <summary>只在真正进战斗的实例上查 Power；模板 / 预览 / 非战斗场景一律返回 null。</summary>
    protected SiMinionPower SafeLivePower()
    {
        try
        {
            return Owner == null ? null : FindLivePower();
        }
        catch (Exception)
        {
            return null;
        }
    }

    protected abstract SiMinionPower FindLivePower();

    /// <summary>只拼已生效的部分：基础行 + 达到阈值的行，数字按当前层数算。</summary>
    public string BuildLiveDescription()
    {
        string entry = Id?.Entry;
        if (entry == null) return string.Empty;

        // 不在战斗中（卡组 / 卡牌库 / 奖励预览）时没有 Power 实例，层数恒为 0，
        // 此时不能把公式算成具体数值（否则行度会写成"造成1点伤害"），改用 .face 里的公式文案。
        if (SafeLivePower() == null)
        {
            // 卡面文案本身已按"基础行 + 层数≥N 档"紧凑写好（描述框只有 243x136，四行左右），
            // 这里只负责不要用实算值把它覆盖掉。
            return Text(entry + ".description");
        }

        int stacks = LiveStacks;
        var lines = new List<string> { BaseLine(entry, stacks) };

        if (stacks >= 3) lines.Add(Text(entry + ".live.t3"));
        if (stacks >= 6) lines.Add(Text(entry + ".live.t6"));
        if (stacks >= 10) lines.Add(Text(entry + ".live.t10"));

        return string.Join("\n", lines.FindAll(line => !string.IsNullOrEmpty(line)));
    }

    /// <summary>基础效果那一行，数字随层数（与升级）变化。</summary>
    protected abstract string BaseLine(string entry, int stacks);

    // ── 悬停 ────────────────────────────────────────────────────────────

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            IHoverTip tip = BuildMinionTip();
            if (tip != null) yield return tip;
            foreach (IHoverTip extra in MechanicTips) yield return extra;
        }
    }

    /// <summary>卡面里标黄机制的简版说明（格挡 / 易伤 / 消耗…），对标原版球状闪电的两个框。</summary>
    protected virtual IEnumerable<IHoverTip> MechanicTips => Array.Empty<IHoverTip>();

    private IHoverTip BuildMinionTip()
    {
        string entry = Id?.Entry;
        if (entry == null) return null;
        if (!LocString.Exists("cards", entry + ".title")) return null;

        var lines = new List<string>
        {
            Format("SICHAR-EVOLUTION.runLine", ("Growth", RunProgress.ToString())),
            Format("SICHAR-EVOLUTION.tierLine", ("Tier", Tier.ToString())),
            Format("SICHAR-EVOLUTION.initLine", ("Stacks", InitialStacks.ToString())),
        };

        if (Tier >= 3)
        {
            lines.Add(Format("SICHAR-EVOLUTION.accelLine", ("Bonus", AcceleratorBonus.ToString())));
        }

        lines.Add(Format("SICHAR-EVOLUTION.repeatLine", ("Gain", ReplayStacks.ToString())));

        lines.Add(Format("SICHAR-EVOLUTION.allStages", Array.Empty<(string, string)>()));
        for (var i = 0; i < StackThresholds.Length; i++)
        {
            int threshold = StackThresholds[i];
            // 悬停框不换行，每条必须短到单行放得下：阈值单独一行，效果另起一行。
            string effect = Text(entry + ".tip." + (i + 1));
            if (string.IsNullOrEmpty(effect)) effect = Text(entry + ".stackTier." + (i + 1));
            lines.Add(Format("SICHAR-EVOLUTION.thresholdLine", ("Stacks", threshold.ToString())));
            lines.Add(Format("SICHAR-EVOLUTION.effectLine", ("Effect", effect)));
        }

        return new HoverTip(new LocString("cards", entry + ".title"), string.Join("\n", lines));
    }

    /// <summary>给引用化物的非化物牌用：标题「化物」+ 一段定义，和化物牌自己的悬停框同款外观。</summary>
    public static IHoverTip KeywordTip()
    {
        var body = new LocString("cards", "SICHAR-EVOLUTION.minionBody");
        return new HoverTip(new LocString("cards", "SICHAR-EVOLUTION.minionTitle"),
            body.Exists() ? body.GetFormattedText() : string.Empty);
    }

    protected static string Text(string key)
    {
        var loc = new LocString("cards", key);
        return loc.Exists() ? loc.GetFormattedText() : string.Empty;
    }

    protected static string Format(string key, params (string Name, string Value)[] args)
    {
        var loc = new LocString("cards", key);
        foreach (var (name, value) in args) loc.Add(name, value);
        return loc.GetFormattedText();
    }

    /// <summary>带数值参数的一行描述。</summary>
    protected static string Line(string key, params (string Name, string Value)[] args) => Format(key, args);
}
