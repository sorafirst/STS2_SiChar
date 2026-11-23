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
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 壤崩：1 费 / 普通 / 攻击 / 全体。
/// 对所有敌人造成 6（升级 8）点伤害；若本回合消耗过息壤，再打一次同样的伤害。
/// 判定与引墨同一套：读战斗历史里的 CardExhaustedEntry，不自己记状态，回合结束自动失效。
/// </summary>
public sealed class SiCollapse : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(6m, ValueProp.Move),
    };

    public SiCollapse()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
    }

    /// <summary>条件成立时卡面发光，提示「现在打是双段」。</summary>
    protected override bool ShouldGlowGoldInternal => WasXirangExhaustedThisTurn;

    private bool WasXirangExhaustedThisTurn
    {
        get
        {
            // 卡牌库 / 奖励预览阶段 Owner、CombatState 都为空，直接返回 false 避免空引用。
            if (Owner == null || CombatState == null)
            {
                return false;
            }

            return CombatManager.Instance.History.Entries
                .OfType<CardExhaustedEntry>()
                .Any(e => e.HappenedThisTurn(CombatState) && e.Actor == Owner.Creature && SiFuel.IsFuel(e.Card));
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int hitCount = WasXirangExhaustedThisTurn ? 2 : 1;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .WithHitCount(hitCount)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}

