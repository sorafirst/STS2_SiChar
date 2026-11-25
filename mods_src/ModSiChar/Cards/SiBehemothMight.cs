using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 巨兽之力：2 费 / 稀有 / 技能 / 消耗。
/// 选择手牌中任意张牌（可以不选），把它们变化为随机化物牌；这些牌本回合可以免费打出。
/// </summary>
public sealed class SiBehemothMight : SiCardModel
{
    public SiBehemothMight() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiFlowPower>() };

    protected override bool IsPlayable =>
        Owner == null || PileType.Hand.GetPile(Owner).Cards.Count(card => card != this) > 0;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> hand = PileType.Hand.GetPile(Owner).Cards.Where(card => card != this).ToList();
        if (hand.Count == 0)
        {
            return;
        }

        List<CardModel> picked = (await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            new CardSelectorPrefs(new LocString("cards", "SICHAR-SI_CREA_PICK_ANY_PROMPT"), 0, hand.Count),
            card => card != this,
            this)).ToList();

        foreach (CardModel card in picked)
        {
            await SiCreaUtil.TransformToRandomCrea(Owner, card);
        }

        int count = picked.Count;
        if (count > 0)
        {
            await PowerCmd.Apply<SiFlowPower>(choiceContext, Owner.Creature, count, Owner.Creature, this);
        }
    }
}
