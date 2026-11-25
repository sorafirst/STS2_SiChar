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
/// 选择手牌中任意张牌（可以不选），把它们变化为随机化物牌；**变化出来的牌**本回合可以免费打出。
/// </summary>
public sealed class SiBehemothMight : SiCardModel
{
    public SiBehemothMight() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    protected override bool IsPlayable =>
        Owner == null || PileType.Hand.GetPile(Owner).Cards.Any(card => card != this);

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

        foreach (CardModel original in picked)
        {
            HashSet<CardModel> before = new(PileType.Hand.GetPile(Owner).Cards);
            await SiCreaUtil.TransformToRandomCrea(Owner, original);

            // 变化后手牌里新出现的那张就是新牌：只给它本回合 0 费。
            CardModel? created = PileType.Hand.GetPile(Owner).Cards.FirstOrDefault(c => !before.Contains(c));
            created?.EnergyCost.SetThisTurnOrUntilPlayed(0);
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);   // 2 → 1 费
}
