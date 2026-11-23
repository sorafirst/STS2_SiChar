using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 机灵的伙计：1 费 / 罕见 / 攻击 / 任意敌人。
/// 造成 6 点伤害并获得 6 点格挡；场上每有 1 层化物层数，两者各 +1。
/// 化物价走「层数总和」而不是「化物个数」（墨阵 / 墨涌 用的是个数）。
///
/// 伤害与格挡分别用 CalculatedDamageVar / CalculatedBlockVar（共用 CalculationBaseVar）：
/// 卡面 {CalculatedDamage:diff()} / {CalculatedBlock:diff()} 才会跟着力量、敏捷、虚弱、易伤、本能刷新。
/// </summary>
public sealed class SiCleverFellow : SiCardModel
{
    /// <summary>描述里提到化物，悬停给出定义。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { SiMinionCard.KeywordTip() };

    public SiCleverFellow()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CalculationBaseVar(6m),
        new ExtraDamageVar(1m),
        new CalculationExtraVar(1m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => MinionStacks(card)),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier((card, _) => MinionStacks(card)),
    };

    /// <summary>场上所有化物的层数总和；没有化物时为 0。</summary>
    private static decimal MinionStacks(CardModel card)
    {
        try
        {
            return card.Owner == null ? 0m : card.Owner.Creature.Powers.OfType<SiMinionPower>().Sum(p => p.Stacks);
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

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(null), DynamicVars.CalculatedBlock.Props, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2m);
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);
        DynamicVars.CalculationExtra.UpgradeValueBy(1m);
    }
}
