using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 墨阵：1 费 / 普通 / 技能 / 自身。
/// 获得 6（升级 8）点格挡，场上每有 1 个化物额外 +3（升级 +4）点。
/// 与 墨涌 同一口径：化物价按 Power 实例数算，格挡走 Move 属性（吃敏捷，和防御牌一致）。
///
/// 走 CalculatedBlockVar：卡面 {CalculatedBlock:diff()} 会跟敏捷等修正一起刷新。
/// </summary>
public sealed class SiInkArray : SiCardModel
{
    /// <summary>描述里提到化物，悬停给出定义（与化物牌自身的悬停框一致）。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { SiMinionCard.KeywordTip() };

    public SiInkArray()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CalculationBaseVar(6m),
        new CalculationExtraVar(3m),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier((card, _) => MinionCount(card)),
    };

    private static decimal MinionCount(CardModel card)
    {
        try
        {
            return card.Owner == null ? 0m : card.Owner.Creature.Powers.OfType<SiMinionPower>().Count();
        }
        catch
        {
            return 0m;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(null), DynamicVars.CalculatedBlock.Props, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2m);
        DynamicVars.CalculationExtra.UpgradeValueBy(1m);
    }
}
