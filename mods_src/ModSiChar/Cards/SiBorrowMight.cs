using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 借势：1 费 / 罕见 / 攻击 / 单体敌人。
/// 10（12）点伤害；手牌中每有 1 张息壤，额外 6（8）点，不设上限。
///
/// 伤害走 CalculatedDamageVar（同本家 PerfectedStrike / AshenStrike）：
/// 卡面 {CalculatedDamage:diff()} 会连力量、虚弱、易伤、本能一起刷新，
/// 结算时 DamageCmd.Attack(CalculatedDamageVar) 也只吃一次修正。
/// </summary>
public sealed class SiBorrowMight : SiCardModel
{
    public SiBorrowMight() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CalculationBaseVar(10m),
        new ExtraDamageVar(6m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => FuelInHand(card)),
    };

    /// <summary>手牌里有息壤时描金，提示「这一张能吃加成」。</summary>
    protected override bool ShouldGlowGoldInternal => SiFuel.HandCount(Owner) > 0;

    private static decimal FuelInHand(CardModel card)
    {
        try
        {
            return SiFuel.HandCount(card.Owner);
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
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2m);
        DynamicVars.ExtraDamage.UpgradeValueBy(2m);
    }
}
