using System;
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
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 巨兽之力：2 费（升级 1）/ 稀有 / 技能 / 消耗。
/// 将手牌中的所有牌变化为随机化物牌。
/// </summary>
public sealed class SiBehemothMight : SiCardModel
{
    public SiBehemothMight() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 先快照：变化会改动手牌集合，不能在遍历时直接改。
        List<CardModel> snapshot = PileType.Hand.GetPile(Owner).Cards
            .Where(card => card != this)
            .ToList();

        foreach (CardModel card in snapshot)
        {
            await SiCreaUtil.TransformToRandomCrea(Owner, card);
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
