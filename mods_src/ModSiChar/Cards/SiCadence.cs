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
/// 行度：2 费 / 稀有 / 能力 / 自身。AOE 输出端。
/// 回合结束对全体敌人造成 (基础 + 层数×1)，层数 ≥ 6 改 (2 + 层数×2)；
/// 3 层【初闻鼓声】仅 1 个敌人时伤害翻倍；10 层【万军破阵】每第 3 回合额外触发一次。
/// 升级：基础 1 → 2。
/// </summary>
public sealed class SiCadence : SiMinionCard
{
    public SiCadence()
        : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override int EffectBase => 1;

    protected override SiMinionPower FindLivePower() => Owner?.Creature?.GetPower<SiCadencePower>();

    protected override IEnumerable<IHoverTip> MechanicTips => new[]
    {
        HoverTipFactory.FromPower<VulnerablePower>(),
    };

    protected override string BaseLine(string entry, int stacks)
    {
        int baseValue = SafeLivePower()?.BaseValue ?? EffectBase;
        int damage = stacks >= 6 ? 2 + stacks * 2 : baseValue + stacks;
        return Line(entry + ".live.base", ("Damage", damage.ToString()));
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 阶位取本次打出之前的值：这一次推进不该让重打收益连跳两级。
        int tierAtPlay = Tier;
        AddRunProgress(1);
        (SiCadencePower power, bool created) = await EnsurePower<SiCadencePower>(choiceContext);
        int gain = created ? SiMinionCard.InitialStacksForTier(tierAtPlay) : SiMinionCard.InitialStacksForTier(System.Math.Min(3, tierAtPlay + 1));
        int bonus = created ? SiMinionCard.AcceleratorBonusForTier(tierAtPlay) : SiMinionCard.AcceleratorBonusForTier(System.Math.Min(3, tierAtPlay + 1));
        Log.Info($"[SiChar] play SiCadence progress={RunProgress} tierAtPlay={tierAtPlay} created={created} gain={gain} bonus={bonus}");
        power?.SeedStacks(gain, EffectBase, bonus);
    }

    protected override void OnUpgrade()
    {
        // 升级只减费：数值不随升级变化，避免卡面写成「2(3)」这种双值。
        EnergyCost.UpgradeBy(-1);
    }
}
