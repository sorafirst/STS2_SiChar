using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Cards;

/// <summary>
/// 解燥（化物）：1 费 / 衍生 / 技能 / 自身 / 保留。消耗手牌中最多 3 张牌（自选）。
/// 定位是「清理牌库」的工具牌：把诅咒、状态、多余的打击烧掉换牌库纯度。
/// </summary>
public sealed class SiQuench : SiCardModel
{
    private const int ExhaustCount = 3;

    public override int MaxUpgradeLevel => 0;

    /// <summary>化物牌标记（黄色关键词，渲染在描述最上面）+ 保留。</summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiChar.Keywords.SiKeywords.Huawu, CardKeyword.Retain };

    public SiQuench() : base(1, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        IEnumerable<CardModel> picked = await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, ExhaustCount),
            null,
            this);

        foreach (CardModel card in picked.ToList())
        {
            await CardCmd.Exhaust(choiceContext, card);
        }
    }
}
