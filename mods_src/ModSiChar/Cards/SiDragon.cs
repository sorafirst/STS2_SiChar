using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 伏龙：1 费 / 稀有 / 技能 / 单体敌人。
/// 把手里 1 张息壤按到目标身上，2 回合后破体：对宿主造成 20（升级 28）点伤害，
/// 并对其它敌人造成等量的一半；宿主提前死亡则立即破体。
///
/// 自己不带「消耗」—— 消耗的是那张息壤，卡本身正常进弃牌堆（若带消耗，1 费稀有卡会太薄）。
/// 没有息壤时不可打出（变灰），否则等于花 1 费空放。
/// </summary>
public sealed class SiDragon : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(40m, ValueProp.Move),
    };

    public SiDragon()
        : base(3, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override bool IsPlayable => Owner == null || SiFuel.CanPay(Owner, 1, this);

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        if (!await SiFuel.Pay(choiceContext, Owner, 1, this))
        {
            return;
        }

        await PowerCmd.Apply<SiDragonPower>(
            choiceContext,
            cardPlay.Target,
            DynamicVars.Damage.BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(8m);   // 40 → 48
    }
}
