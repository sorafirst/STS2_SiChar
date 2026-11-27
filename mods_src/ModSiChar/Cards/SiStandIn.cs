#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 替身：1 费 / 稀有 / 技能 / 自身 / 消耗。
/// 你受到的下 1 次伤害改由随机敌人承受；升级补保留，可以在手里压着等大招。
/// 与 地垒 是同一套防守思路的两端：地垒让格挡不消失，替身让穿透的那一截替你去挨。
/// </summary>
public sealed class SiStandIn : SiCardModel
{
    public SiStandIn() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    // 图标是纯装饰：加载失败绝不能连坐整张卡牌（卡牌库曾经因为这里抛异常而整页空白）。
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            try
            {
                return new[] { HoverTipFactory.FromPower<SiStandInPower>() };
            }
            catch (Exception)
            {
                return Array.Empty<IHoverTip>();
            }
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new PowerVar<SiStandInPower>("StandIn", 1m),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(Owner, "Owner");
        await PowerCmd.Apply<SiStandInPower>(choiceContext, Owner.Creature, DynamicVars["StandIn"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}
