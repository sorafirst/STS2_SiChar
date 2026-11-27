using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Cards;

/// <summary>
/// 枢转：0 费 / 罕见 / 技能 / 自身。
/// 消耗 1 张息壤，获得 2（升级 3）点能量并抽 1 张牌。
///
/// 这是把"燃料"换成"当回合节奏"的转化口：0 费进、净赚 2 点能量 + 1 张牌，
/// 代价是烧掉一张息壤（息壤本身是 0 费抽 2 弃 1 的牌，所以这等于用一次过牌换两点能量）。
/// 抽牌让它同时承担"补给"：烧掉燃料之后立刻有牌可打，避免 0 费空转。
/// </summary>
public sealed class SiPivot : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new EnergyVar(2),
        new CardsVar(1),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        HoverTipFactory.FromCard(ModelDb.Card<SiXirang>()),
    };

    public SiPivot()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    /// <summary>手牌里没有息壤时不可打出（变灰），和封印/壤崩的判定同源。</summary>
    protected override bool IsPlayable => Owner == null || SiFuel.CanPay(Owner, 1, this);

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await SiFuel.Pay(choiceContext, Owner, 1, this))
        {
            return;
        }

        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1m);
    }
}
