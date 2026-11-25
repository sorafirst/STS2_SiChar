using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>行度·铭：铭刻强化版，抽 4 张，写意每 15 层额外抽 1。</summary>
public sealed class SiCadenceInscribed : SiCardModel
{
    public override int MaxUpgradeLevel => 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiChar.Keywords.SiKeywords.Huawu, CardKeyword.Retain };
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar> { new WriteIntentCardsVar(4, 15m) };
    public SiCadenceInscribed() : base(1, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int extra = 0;
        try { extra = (int)Math.Floor(SiWriteIntent.Of(Owner) / 15m); } catch { }
        await CardPileCmd.Draw(choiceContext, 4 + extra, Owner);
    }
}

/// <summary>存禄·铭：铭刻强化版，13 格挡，写意每 5 层额外 +1。</summary>
public sealed class SiFortuneInscribed : SiCardModel
{
    public override int MaxUpgradeLevel => 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiChar.Keywords.SiKeywords.Huawu, CardKeyword.Retain };
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CalculationBaseVar(13m),
        new CalculationExtraVar(1m),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier((card, _) => Steps.Of(card, 5m)),
    };
    public SiFortuneInscribed() : base(1, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(null), DynamicVars.CalculatedBlock.Props, cardPlay);
    }
}

/// <summary>用奇·铭：铭刻强化版，15 伤害，写意每 3 层额外 +1。</summary>
public sealed class SiStratagemInscribed : SiCardModel
{
    public override int MaxUpgradeLevel => 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiChar.Keywords.SiKeywords.Huawu, CardKeyword.Retain };
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CalculationBaseVar(15m),
        new ExtraDamageVar(1m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => Steps.Of(card, 3m)),
    };
    public SiStratagemInscribed() : base(1, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.CalculatedDamage.Calculate(cardPlay.Target))
            .FromCard(this, cardPlay).Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }
}

/// <summary>解燥·铭：铭刻强化版，获得 3 点能量，写意每 20 层额外 +1。</summary>
public sealed class SiQuenchInscribed : SiCardModel
{
    public override int MaxUpgradeLevel => 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiChar.Keywords.SiKeywords.Huawu, CardKeyword.Retain };
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar> { new WriteIntentEnergyVar(3, 20m) };
    public SiQuenchInscribed() : base(1, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int extra = 0;
        try { extra = (int)Math.Floor(SiWriteIntent.Of(Owner) / 20m); } catch { }
        await PlayerCmd.GainEnergy(3 + extra, Owner);
    }
}

/// <summary>写意缩放的步数计算（铭刻版共用）。</summary>
internal static class Steps
{
    internal static decimal Of(CardModel card, decimal threshold)
    {
        try { return card.Owner == null ? 0m : Math.Floor(SiWriteIntent.Of(card.Owner) / threshold); }
        catch { return 0m; }
    }
}
