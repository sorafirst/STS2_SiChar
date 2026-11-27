using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 息壤爆发：把一张息壤当燃料烧掉，换一次高额单体伤害。
/// 与封印共用同一条「找燃料 -> CardCmd.Exhaust」路径，所以两张牌对
/// 「手里有没有息壤」的判定完全一致：IsPlayable 为 false 时引擎自动画成灰牌。
/// 18 点 / 1 费远超普通攻击的每能量伤害基线（Common 中位 7.25），
/// 溢价来自消耗一张息壤 —— 那张牌本可以换成封印的 1 易伤 + 1 虚弱。
/// </summary>
public sealed class SiBurst : SiCardModel
{
    public SiBurst() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(18m, ValueProp.Move)
    };

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override bool IsPlayable
    {
        get
        {
            if (Owner == null)
            {
                return true; // 卡牌库 / 奖励预览时 Owner 为空，不该显示成灰牌
            }

            return SiFuel.CanPay(Owner, 1, this);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        if (!await SiFuel.Pay(choiceContext, Owner, 1, this))
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6m);
}
