using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Cards;

/// <summary>
/// 薪尽：1 费 / 罕见 / 技能 / 自身。
/// 弃 1 张牌，把 2（升级 3）张息壤加入手牌。
/// 与灌壤的分工：灌壤要攻击命中、产出进抽牌堆；薪尽不用命中，按费出手，
/// 但要付一张手牌 —— 是「手上没货时的应急产地」，也是弃牌触发的开关。
/// 先弃再生：手牌满 10 张时先腾出一格，否则新牌会被手牌上限挤掉。
/// </summary>
public sealed class SiKindling : SiCardModel
{
    public SiKindling() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(2),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        HoverTipFactory.FromCard(ModelDb.Card<SiXirang>()),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        bool hasOtherCard = CardPile.GetCards(Owner, PileType.Hand).Any(c => !ReferenceEquals(c, this));
        if (hasOtherCard)
        {
            await CardCmd.Discard(
                choiceContext,
                await CardSelectCmd.FromHandForDiscard(
                    choiceContext,
                    Owner,
                    new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 1),
                    null,
                    this));
        }

        int count = DynamicVars.Cards.IntValue;
        for (int i = 0; i < count; i++)
        {
            await SiXirang.CreateInHand(Owner);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}
