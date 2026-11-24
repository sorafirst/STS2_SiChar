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
/// 机灵的伙计：1 费 / 罕见 / 攻击 / 单体。
/// 造成 6 + 写意 层数的伤害，获得 6 + 写意 层数的格挡。
/// 化物改版：原来读「化物层数总和」，现在读全局写意层数（同一个数字）。
/// </summary>
public sealed class SiCleverFellow : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CalculationBaseVar(6m),
        new ExtraDamageVar(1m),
        new CalculationExtraVar(1m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => WriteIntentOf(card)),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier((card, _) => WriteIntentOf(card)),
    };

    public SiCleverFellow()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    private static decimal WriteIntentOf(CardModel card)
    {
        try
        {
            return card.Owner == null ? 0m : SiWriteIntent.Of(card.Owner);
        }
        catch
        {
            return 0m;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        decimal stacks = WriteIntentOf(this);

        if (cardPlay.Target != null && stacks >= 0m)
        {
            await DamageCmd.Attack(DynamicVars.CalculatedDamage.Calculate(cardPlay.Target))
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(null), DynamicVars.CalculatedBlock.Props, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2m);
    }
}
