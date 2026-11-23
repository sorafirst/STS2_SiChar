using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 引墨：1 费 / 普通 / 攻击 / 单体。
/// 造成 8（升级 9）点伤害，抽 1（升级 2）张牌；如果本回合消耗过息壤，再抽 1 张牌。
/// 定位是息壤流的「过牌起手」：配合封印、息壤爆发、枢转这些先烧息壤的动作，
/// 一张 1 费牌同时完成单体输出 + 两张过牌。
/// 「本回合是否消耗过息壤」与宏桥同一套判定 —— 读战斗历史里的 CardExhaustedEntry，
/// 不自己记状态，回合结束自动失效。
/// </summary>
public sealed class SiInkTrace : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(8m, ValueProp.Move),
        new CardsVar(1),
    };

    /// <summary>描述里提到息壤，悬停直接看到息壤本体。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        HoverTipFactory.FromCard(ModelDb.Card<SiXirang>()),
    };

    public SiInkTrace()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    /// <summary>条件成立时卡面发光，提示「现在打能多抽一张」。</summary>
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
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        // 基础过牌在前、条件过牌在后：抽牌会触发洗牌/自然消耗等连锁，
        // 先后顺序影响玩家看到的手牌，先给保底那一张更符合预期。
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);

        if (WasXirangExhaustedThisTurn)
        {
            // 条件追加固定 1 张：不再吃 CardsVar，避免升级后一次抽 4 张。
            await CardPileCmd.Draw(choiceContext, 1, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1m);   // 8 → 9
        DynamicVars.Cards.UpgradeValueBy(1m);    // 1 → 2
    }
}
