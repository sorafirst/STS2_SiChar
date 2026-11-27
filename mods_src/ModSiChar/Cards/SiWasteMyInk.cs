using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 还想浪费我的笔墨！：1 费 / 稀有 / 攻击 / 全体。
/// 对所有敌人造成 2（升级 3）点伤害；本场战斗中每生成过 1 张牌，额外造成 1 次伤害。
/// </summary>
public sealed class SiWasteMyInk : SiCardModel
{
    public SiWasteMyInk() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(2m, ValueProp.Move),
        new CalculationBaseVar(1m),
        new CalculationExtraVar(1m),
        new CalculatedVar("Hits").WithMultiplier((card, _) => Generated(card)),
    };

    private static decimal Generated(CardModel card)
    {
        try
        {
            ICombatState? state = card.CombatState;
            if (state == null || card.Owner == null)
            {
                return 0m;
            }

            return MegaCrit.Sts2.Core.Combat.CombatManager.Instance.History.Entries
                .OfType<CardGeneratedEntry>()
                .Count(e => e.Creator == card.Owner);
        }
        catch
        {
            return 0m;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int hits = 1 + (int)Generated(this);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .WithHitCount(hits)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1m);   // 2 → 3
}
