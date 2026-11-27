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
/// 回响：3 费 / 稀有 / 能力 / 自身 / 虚无。
/// 每回合第一张牌结算后复制一张入手，复制品本回合 0 费且带消耗。
/// 定位是「把回合第一张的节奏变成两份」：先打节流再打它的复制、先打落墨再补一刀，
/// 它自己不算第一张（能力结算完，第一张额度留给下一张牌）。
/// 平衡改动：费用 2 → 3，并加「虚无」；升级从「减 1 费」改为「移除虚无」。
/// </summary>
public sealed class SiEcho : SiCardModel
{
    public SiEcho() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self) { }

    /// <summary>虚无：回合结束时若还在手里就被消耗（升级移除）。</summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Ethereal };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new PowerVar<SiEchoPower>("Echo", 1m),
    };

    // 图标是纯装饰：加载失败绝不能连坐整张卡牌（卡牌库曾经因为这里抛异常而整页空白）。
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            try
            {
                return new[] { HoverTipFactory.FromPower<SiEchoPower>() };
            }
            catch (Exception)
            {
                return Array.Empty<IHoverTip>();
            }
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(Owner, "Owner");
        await PowerCmd.Apply<SiEchoPower>(choiceContext, Owner.Creature, DynamicVars["Echo"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Ethereal);
}
