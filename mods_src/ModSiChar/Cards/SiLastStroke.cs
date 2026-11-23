#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Keywords;

namespace SiChar.Cards;

/// <summary>
/// 最后一笔：2 费 / 罕见 / 攻击 / 单体。
/// 11（13）点伤害；每层墨痕额外 8（10）点，打出后消耗目标身上全部墨痕。
///
/// 走 CalculatedDamageVar：倍率直接取「目标身上的墨痕层数」，
/// 所以卡面在选目标时会显示真实总伤害（含力量等修正），不再只显示基础值。
/// </summary>
public sealed class SiLastStroke : SiCardModel
{
    public SiLastStroke() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CalculationBaseVar(11m),
        new ExtraDamageVar(8m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((_, target) => InkStacks(target)),
    };

    private static decimal InkStacks(Creature? target)
    {
        try
        {
            return target == null ? 0m : SiInk.Stacks(target);
        }
        catch
        {
            return 0m;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.CalculatedDamage)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await SiInk.Consume(choiceContext, cardPlay.Target, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2m);
        DynamicVars.ExtraDamage.UpgradeValueBy(2m);
    }
}
