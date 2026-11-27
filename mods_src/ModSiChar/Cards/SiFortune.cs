using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>存禄（化物）：1 费 / 衍生 / 技能 / 保留。10 格挡，写意每 5 层额外 +1。</summary>
public sealed class SiFortune : SiCardModel
{
    public override int MaxUpgradeLevel => 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiChar.Keywords.SiKeywords.Huawu, CardKeyword.Retain };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CalculationBaseVar(10m),
        new CalculationExtraVar(1m),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier((card, _) => Steps(card)),
    };

    public SiFortune() : base(1, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    private static decimal Steps(CardModel card)
    {
        try { return card.Owner == null ? 0m : Math.Floor(SiWriteIntent.Of(card.Owner) / 5m); }
        catch { return 0m; }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(null), DynamicVars.CalculatedBlock.Props, cardPlay);
    }
}
