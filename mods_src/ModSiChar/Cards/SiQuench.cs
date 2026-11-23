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
/// 解燥：1 费 / 罕见 / 能力 / 自身。运转端。
/// 回合开始可消耗手牌 1 张：默认只吃状态 / 诅咒；3 层【兴云】放宽到任意一张；
/// 6 层【降雨】每次消耗抽 1；10 层【消热恼】每回合首次消耗 +1 能量。
/// 升级：只减 1 费。
/// 全部可放弃，没有合法牌时完全不弹窗（见 SiQuenchPower）。
/// </summary>
public sealed class SiQuench : SiMinionCard
{
    public SiQuench()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override SiMinionPower FindLivePower() => Owner?.Creature?.GetPower<SiQuenchPower>();

    protected override IEnumerable<IHoverTip> MechanicTips => new[]
    {
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

    /// <summary>卡面第一行只有本体效果；格挡已移除，不再拼升级行。</summary>
    protected override string BaseLine(string entry, int stacks) => Line(entry + ".live.base");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 阶位取本次打出之前的值：这一次推进不该让重打收益连跳两级。
        int tierAtPlay = Tier;
        AddRunProgress(1);
        (SiQuenchPower power, bool created) = await EnsurePower<SiQuenchPower>(choiceContext);
        int gain = created ? SiMinionCard.InitialStacksForTier(tierAtPlay) : SiMinionCard.InitialStacksForTier(System.Math.Min(3, tierAtPlay + 1));
        int bonus = created ? SiMinionCard.AcceleratorBonusForTier(tierAtPlay) : SiMinionCard.AcceleratorBonusForTier(System.Math.Min(3, tierAtPlay + 1));
        Log.Info($"[SiChar] play SiQuench progress={RunProgress} tierAtPlay={tierAtPlay} created={created} gain={gain} bonus={bonus}");
        power?.SeedStacks(gain, 0, bonus);
    }

    protected override void OnUpgrade()
    {
        // 升级只减费：数值不随升级变化，避免卡面写成「2(3)」这种双值。
        EnergyCost.UpgradeBy(-1);
    }
}
