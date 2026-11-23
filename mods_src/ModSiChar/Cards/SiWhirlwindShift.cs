#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Keywords;

namespace SiChar.Cards;

/// <summary>
/// 斗转星移：X 费 / 稀有 / 攻击 / 单体。
/// 造成 11（14）点伤害 X 次；目标身上每有 1 层墨痕，额外多打 1 次（抵 1 点能量的意思）。
/// 引擎里 X 的取值是 ResolveEnergyXValue()（Eradicate 同款），所以实际连击数
/// = 这一下花掉的能量 + 目标墨痕层数 —— 能量还是照常吃干，墨痕负责把 X 抬高。
/// </summary>
public sealed class SiWhirlwindShift : SiCardModel
{
    public SiWhirlwindShift() : base(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }

    protected override bool HasEnergyCostX => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(11m, ValueProp.Move),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        int hits = ResolveEnergyXValue() + SiInk.Stacks(cardPlay.Target);
        if (hits <= 0)
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .WithHitCount(hits)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
