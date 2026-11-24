using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 移花接木：1 费 / 攻击 / 单体。
/// 造成 8 点伤害；本回合你每造成 1 次伤害，写意 2（升级 3）—— 挂 SiYihuaPower 提示位，回合结束消失。
/// </summary>
public sealed class SiTransplant : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(8m, ValueProp.Move),
        new IntVar("WriteIntent", 2m),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    public SiTransplant() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        // 先挂「每次伤害 → 写意」的能力，再打伤害：自己这一下也算 1 次。
        SiYihuaPower? mark = await PowerCmd.Apply<SiYihuaPower>(
            choiceContext, Owner.Creature, DynamicVars["WriteIntent"].IntValue, Owner.Creature, this);
        if (mark != null)
        {
            mark.Target = cardPlay.Target;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars["WriteIntent"].UpgradeValueBy(1m);   // 2 → 3
}
