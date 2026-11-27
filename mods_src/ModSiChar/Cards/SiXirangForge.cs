using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 喷涌：2 费罕见能力，每个我方回合开始时将 1 张息壤加入手牌；升级后费用 2 → 1。
/// 定位是"产能引擎"——枢壤仪只在战斗开始给 1 张、天有洪炉打一次给 1 张，
/// 全靠它们时一局只有 2 张息壤，消耗流根本转不起来；这张牌把产能变成每回合稳定输出。
/// 升级用 EnergyCost.UpgradeBy(-1)，与原版 Abundance（丰饶）同一写法，
/// 因为费用不在 DynamicVars 里，改不了数值只能改费用。
/// </summary>
public sealed class SiXirangForge : SiCardModel
{
    /// <summary>对标原版污秽攻击的“黏液”缩略图：悬停时直接看到息壤本体。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        HoverTipFactory.FromCard(ModelDb.Card<SiXirang>()),
    };


    public SiXirangForge() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        // 层数 = 每回合生成几张；名字留给本地化 {SiXirangForgePower:diff()} 以外的说明用。
        new PowerVar<SiXirangForgePower>("PerTurn", 1m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiXirangForgePower>(
            choiceContext, Owner.Creature, DynamicVars["PerTurn"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
