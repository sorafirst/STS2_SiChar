#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 节流：2 费 / 罕见 / 攻击 / 单体敌人。
/// 造成 13（16）点伤害，然后发 1（2）次「免燃料额度」：
/// 接下来这么多次需要烧息壤的牌，可以不带燃料直接打出（一次打出抵 1 次额度）。
///
/// 与旧版差别：旧版是选一张手牌把它的燃料门槛永久拆掉（定点手术，得先抓到那张牌才有收益）；
/// 新版是给自己发额度，节流本身打出去就生效，不依赖手牌结构。
/// 额度在 SiFuel 里统一记账，过载叠的加价也被这一次额度一起吞掉。
/// </summary>
public sealed class SiThrottle : SiCardModel
{
    public SiThrottle() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(13m, ValueProp.Move),
        new IntVar("FreeHits", 1m),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        // 额度挂在能力上：状态栏能看到还剩几层，战斗结束随能力一起消失。
        int freeHits = (int)DynamicVars["FreeHits"].BaseValue;
        await PowerCmd.Apply<SiThriftPower>(choiceContext, Owner.Creature, freeHits, null, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["FreeHits"].UpgradeValueBy(1m);
    }
}
