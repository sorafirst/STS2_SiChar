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

using MegaCrit.Sts2.Core.Entities.Players;

namespace SiChar.Cards;

/// <summary>解燥（化物）：1 费 / 衍生 / 技能 / 保留。获得 2 点能量，写意每 20 层额外 +1。</summary>
public sealed class SiQuench : SiCardModel
{
    public override int MaxUpgradeLevel => 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Retain };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new EnergyVar(2),
        new WriteIntentScaledVar("EnergyNow", 2m, 1m, 20m),
    };

    public SiQuench() : base(1, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int extra = 0;
        try { extra = (int)Math.Floor(SiWriteIntent.Of(Owner) / 20m); } catch { }
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue + extra, Owner);
    }
}
