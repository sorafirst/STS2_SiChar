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

/// <summary>行度（化物）：1 费 / 衍生 / 技能 / 保留。抽 2 张，写意每 10 层额外抽 1。</summary>
public sealed class SiCadence : SiCardModel
{
    public override int MaxUpgradeLevel => 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Retain };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(2),
        new WriteIntentScaledVar("CardsNow", 2m, 1m, 10m),
    };

    public SiCadence() : base(1, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int extra = 0;
        try { extra = (int)Math.Floor(SiWriteIntent.Of(Owner) / 10m); } catch { }
        await CardPileCmd.Draw(choiceContext, 2 + extra, Owner);
    }
}
