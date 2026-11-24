using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace SiChar.Cards;

/// <summary>
/// 行度（化物）：1 费 / 衍生 / 技能 / 自身 / 保留。抽 3 张牌。
/// 化物改版（v1.5.x）：原来的「行度能力牌」和它的层数体系一起移除，
/// 化物统一改成「手里的一张 0~1 费衍生牌」，效果直接、当回合结算。
/// </summary>
public sealed class SiCadence : SiCardModel
{
    public override int MaxUpgradeLevel => 0;

    /// <summary>化物牌标记（黄色关键词，渲染在描述最上面）+ 保留。</summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiChar.Keywords.SiKeywords.Huawu, CardKeyword.Retain };

    public SiCadence() : base(1, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(3),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }
}
