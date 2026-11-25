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
/// 巨兽之力：1 费 / 稀有 / 技能 / 消耗。
/// 选择手牌中任意张牌（可以不选），将其变化为随机化物牌；升级后改为任选一种化物牌。
/// </summary>
public sealed class SiBehemothMight : SiCardModel
{
    public SiBehemothMight() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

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

        if (picked.Count == 0)
        {
            return;
        }

        if (!IsUpgraded)
        {
            foreach (CardModel original in picked)
            {
                await SiCreaUtil.TransformToRandomCrea(Owner, original);
            }

            return;
        }

        // 升级：逐张选择要变成哪一种化物。
        foreach (CardModel original in picked)
        {
            CardModel? chosen = (await CardSelectCmd.FromSimpleGrid(
                choiceContext,
                SiCreaUtil.Candidates(Owner),
                Owner,
                new CardSelectorPrefs(new LocString("cards", "SICHAR-SI_CREA_TRANSFORM_PROMPT"), 1))).FirstOrDefault();

            if (chosen is SiCadence) await CardCmd.TransformTo<SiCadence>(original);
            else if (chosen is SiFortune) await CardCmd.TransformTo<SiFortune>(original);
            else if (chosen is SiQuench) await CardCmd.TransformTo<SiQuench>(original);
            else if (chosen is SiStratagem) await CardCmd.TransformTo<SiStratagem>(original);
            else await SiCreaUtil.TransformToRandomCrea(Owner, original);
        }
    }
}
