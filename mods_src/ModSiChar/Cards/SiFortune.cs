using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.HoverTips;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 存禄：1 费 / 普通 / 能力 / 自身。防御端。
/// 局外每打出一次 RunProgress +1（先加后判，所以第 3 次打出当次就吃 2 阶的预置层数）。
/// 场内：回合结束获得 (基础 + 层数×1) 格挡，层数 ≥ 6 改 ×2；
/// 3 层【初具规模】获得格挡时抽 1（每回合限 1 次）；10 层【金城汤池】回合结束保留格挡。
/// 升级：基础 2 → 3。全部效果判定在 SiFortunePower。
/// </summary>
public sealed class SiFortune : SiMinionCard
{
    public SiFortune()
        : base(1, CardType.Power, CardRarity.Common, TargetType.Self)
    {
    }

    public override int EffectBase => 2;

    protected override SiMinionPower FindLivePower() => Owner?.Creature?.GetPower<SiFortunePower>();

    protected override IEnumerable<IHoverTip> MechanicTips => new[] { HoverTipFactory.Static(StaticHoverTip.Block) };

    protected override string BaseLine(string entry, int stacks)
    {
        int baseValue = SafeLivePower()?.BaseValue ?? EffectBase;
        int block = stacks >= 6 ? 2 + stacks * 2 : baseValue + stacks;
        return Line(entry + ".live.base", ("Block", block.ToString()));
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 阶位取本次打出之前的值：这一次推进不该让重打收益连跳两级。
        int tierAtPlay = Tier;
        AddRunProgress(1);
        (SiFortunePower power, bool created) = await EnsurePower<SiFortunePower>(choiceContext);
        int gain = created ? SiMinionCard.InitialStacksForTier(tierAtPlay) : SiMinionCard.InitialStacksForTier(System.Math.Min(3, tierAtPlay + 1));
        int bonus = created ? SiMinionCard.AcceleratorBonusForTier(tierAtPlay) : SiMinionCard.AcceleratorBonusForTier(System.Math.Min(3, tierAtPlay + 1));
        Log.Info($"[SiChar] play SiFortune progress={RunProgress} tierAtPlay={tierAtPlay} created={created} gain={gain} bonus={bonus}");
        power?.SeedStacks(gain, EffectBase, bonus);
    }

    protected override void OnUpgrade()
    {
        // 升级只减费：数值不随升级变化，避免卡面写成「2(3)」这种双值。
        EnergyCost.UpgradeBy(-1);
    }
}
