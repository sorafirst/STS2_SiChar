using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 用奇：1 费 / 罕见 / 能力 / 自身。单体输出端。
/// 每打出 1 张攻击牌触发：伤害 (基础 + 层数×1)，层数 ≥ 10 改 1 + 层数×2；
/// 3 层【锋芒初露】每次触发获得 1 格挡；6 层【见血封喉】每回合第一次触发额外造成 6 点伤害。
/// 升级：基础 1 → 2。
/// </summary>
public sealed class SiStratagem : SiMinionCard
{
    public SiStratagem()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override int EffectBase => 1;

    protected override SiMinionPower FindLivePower() => Owner?.Creature?.GetPower<SiStratagemPower>();

    protected override IEnumerable<IHoverTip> MechanicTips => new IHoverTip[]
    {
        HoverTipFactory.Static(StaticHoverTip.Block),
        HoverTipFactory.FromPower<VulnerablePower>(),
    };

    protected override string BaseLine(string entry, int stacks)
    {
        int baseValue = SafeLivePower()?.BaseValue ?? EffectBase;
        int damage = stacks >= 10 ? 1 + stacks * 2 : baseValue + stacks;
        return Line(entry + ".live.base", ("Damage", damage.ToString()));
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 阶位取本次打出之前的值：这一次推进不该让重打收益连跳两级。
        int tierAtPlay = Tier;
        AddRunProgress(1);
        (SiStratagemPower power, bool created) = await EnsurePower<SiStratagemPower>(choiceContext);
        int gain = created ? SiMinionCard.InitialStacksForTier(tierAtPlay) : SiMinionCard.InitialStacksForTier(System.Math.Min(3, tierAtPlay + 1));
        int bonus = created ? SiMinionCard.AcceleratorBonusForTier(tierAtPlay) : SiMinionCard.AcceleratorBonusForTier(System.Math.Min(3, tierAtPlay + 1));
        Log.Info($"[SiChar] play SiStratagem progress={RunProgress} tierAtPlay={tierAtPlay} created={created} gain={gain} bonus={bonus}");
        power?.SeedStacks(gain, EffectBase, bonus);
    }

    protected override void OnUpgrade()
    {
        // 升级只减费：数值不随升级变化，避免卡面写成「2(3)」这种双值。
        EnergyCost.UpgradeBy(-1);
    }
}
