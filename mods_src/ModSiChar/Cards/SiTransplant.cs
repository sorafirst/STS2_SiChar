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
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 移花接木：1 费 / 攻击 / 单体。
/// 造成 8 点伤害；本回合你每对目标造成过 1 次伤害（含本次），写意 2。
/// 倍率写法照 SiInkTrace / 向渊行：读战斗历史的 DamageReceivedEntry，不自己记状态。
/// </summary>
public sealed class SiTransplant : SiCardModel
{
    private const int WriteIntentPerHit = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(8m, ValueProp.Move),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    public SiTransplant() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    private int HitsOnTarget(MegaCrit.Sts2.Core.Entities.Creatures.Creature? target)
    {
        if (Owner == null || CombatState == null || target == null)
        {
            return 0;
        }

        return CombatManager.Instance.History.Entries
            .OfType<DamageReceivedEntry>()
            .Count(e => e.HappenedThisTurn(CombatState) && e.Receiver == target && e.Dealer == Owner.Creature);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        int hits = HitsOnTarget(cardPlay.Target);
        if (hits <= 0)
        {
            return;
        }

        await SiWriteIntent.Add(choiceContext, Owner, hits * WriteIntentPerHit, this);
    }
}
