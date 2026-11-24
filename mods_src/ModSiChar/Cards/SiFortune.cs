using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 存禄（化物）：1 费 / 衍生 / 技能 / 自身 / 保留。获得 10 点格挡。
/// </summary>
public sealed class SiFortune : SiCardModel
{
    public override int MaxUpgradeLevel => 0;

    /// <summary>化物牌标记（黄色关键词，渲染在描述最上面）+ 保留。</summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiChar.Keywords.SiKeywords.Huawu, CardKeyword.Retain };

    public SiFortune() : base(1, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new BlockVar(10m, ValueProp.Move),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }
}
