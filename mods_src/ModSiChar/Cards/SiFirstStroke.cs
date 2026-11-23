#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 起笔：0 费 / 普通 / 攻击 / 任意敌人。造成 6（9）点伤害。
/// 墨痕流的开局笔：0 费不占节奏，用来在落墨之前先把手里的能量腾出来。
/// </summary>
public sealed class SiFirstStroke : SiCardModel
{
    public SiFirstStroke() : base(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(6m, ValueProp.Move)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        // 必须走 DamageCmd.Attack 而不是 CreatureCmd.Damage：后者只是「扣血」，
        // 不会触发任何「攻击」相关的钩子（Hook.AfterAttack / 受击反弹 / 化物计数 / 剑击出手等），
        // 卡面虽然是攻击牌，实战里却不算「打出了一次攻击」。
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
