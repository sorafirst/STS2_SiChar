using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 向渊行：1 费罕见攻击，基础 7(10) 点伤害。
/// 段数 = 1 + 本回合内消耗过的息壤张数，卡面用 {CalculatedHits:diff()} 实时显示。
/// 写法照抄原版 Finisher（终结技）：CalculationBase 1 + CalculationExtra 1 × 乘数，
/// 乘数由 WithMultiplier 的静态委托从战斗历史里数，Calculate() 得到最终段数。
/// </summary>
public sealed class SiAbyssWalk : SiCardModel
{
    private const string CalculatedHitsKey = "CalculatedHits";

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(7m, ValueProp.Move),
        // 段数公式：CalculationBase + CalculationExtra × 乘数 = 1 + 1 × 本回合消耗的息壤数。
        new CalculationBaseVar(1m),
        new CalculationExtraVar(1m),
        new CalculatedVar(CalculatedHitsKey).WithMultiplier((CardModel card, Creature target) =>
            CombatManager.Instance.History.Entries
                .OfType<CardExhaustedEntry>()
                .Count(e => e.HappenedThisTurn(card.CombatState) && e.Actor == card.Owner.Creature && SiFuel.IsFuel(e.Card))),
    };

    public SiAbyssWalk()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    private int HitCount() => (int)((CalculatedVar)DynamicVars[CalculatedHitsKey]).Calculate(null);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .WithHitCount(HitCount())
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
