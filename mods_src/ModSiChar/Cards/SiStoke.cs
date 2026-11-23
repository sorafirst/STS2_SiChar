using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 焚灶：1 费 / 罕见 / 攻击 / 任意敌人。
/// 烧掉 1 张息壤换一次打击；若目标身上有易伤，这一击改为打全体敌人。
/// 设计目的：罕见层的第二个消耗口（第一个是画中争锋），让 6 张计数器不再只有一个出口。
/// 单体 12(16) 低于 息壤爆发 的 18(24)，换的是「目标已挂易伤时自动升格为群伤」。
/// 是否群伤在结算时读目标身上的 VulnerablePower，不是在选目标时判断 ——
/// 所以先上易伤再打，顺序仍然有意义。
/// </summary>
public sealed class SiStoke : SiCardModel
{
    public SiStoke() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(12m, ValueProp.Move),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        HoverTipFactory.FromCard(ModelDb.Card<SiXirang>()),
        HoverTipFactory.FromPower<VulnerablePower>(),
    };

    /// <summary>手里没有息壤时变灰，和封印、枢转同一判定。</summary>
    protected override bool IsPlayable => Owner == null || SiFuel.CanPay(Owner, 1, this);

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        if (!await SiFuel.Pay(choiceContext, Owner, 1, this))
        {
            return;
        }

        decimal damage = DynamicVars.Damage.BaseValue;
        bool splash = (cardPlay.Target.GetPower<VulnerablePower>()?.Amount ?? 0m) > 0m;

        if (splash)
        {
            await DamageCmd.Attack(damage)
                .FromCard(this, cardPlay)
                .TargetingAllOpponents(CombatState)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
        else
        {
            await DamageCmd.Attack(damage)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4m);
}
