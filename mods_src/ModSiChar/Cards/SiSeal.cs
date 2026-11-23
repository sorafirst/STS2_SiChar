using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 封印：0 费 攻击牌，3(4) 点直伤，消耗 1 张息壤时才追加虚弱 + 易伤（升级后各 2 层）。
/// 没有息壤也照样能打，只是少掉减益那一段 —— 前期不会有废牌，有资源时才吃满收益。
/// </summary>
public sealed class SiSeal : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(3m, ValueProp.Move),
        new PowerVar<VulnerablePower>(1m),
        new PowerVar<WeakPower>(1m),
    };

    public SiSeal() : base(0, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
    }

    /// <summary>手里有息壤时描金，提示"这一张能吃满收益"。</summary>
    protected override bool ShouldGlowGoldInternal => SiFuel.CanPay(Owner, 1, this);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        // 先付燃料再结算伤害：Exhaust 不走"打出"流程，所以息壤的抽2弃1不会触发，
        // 但禁区/怒潮这些监听 AfterCardExhausted 的能力会在伤害之前先看到这次消耗。
        bool paid = await SiFuel.Pay(choiceContext, Owner, 1, this);

        // 先结算直伤：此时易伤还没挂上，所以这段伤害不吃自己施加的易伤加成（与原版 Bash 的"先伤后减益"一致）。
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        // 没吃到息壤就到此为止：纯直伤，不挂减益。
        if (!paid)
        {
            return;
        }

        await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, DynamicVars["VulnerablePower"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, DynamicVars["WeakPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1m);   // 3 → 4
        DynamicVars["VulnerablePower"].UpgradeValueBy(1m);   // 1 → 2
        DynamicVars["WeakPower"].UpgradeValueBy(1m);         // 1 → 2
    }
}
