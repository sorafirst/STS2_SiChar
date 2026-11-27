#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 谁都不许扫兴：2 费 / 稀有 / 攻击 / 单体。
/// 造成 8（11）点伤害，消耗牌堆每有 1 张牌额外 4（6）点。
/// 本家 AshenStrike 的同一口径：PileType.Exhaust.GetPile(Owner).Cards，
/// 算的是「这场战斗里已经烧掉的东西」，所以息壤、墨壤、被消耗的牌全都在里面。
///
/// 同 SiInkSurge：走 CalculationBase / ExtraDamage / CalculatedDamage 三件套，
/// 卡面 {CalculatedDamage:diff()} 才会跟力量、虚弱、易伤、本能一起变。
/// </summary>
public sealed class SiSpoilsport : SiCardModel
{
    public SiSpoilsport() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CalculationBaseVar(8m),
        new ExtraDamageVar(4m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => BurnedCount(card)),
    };

    /// <summary>消耗牌堆张数；卡牌库/预览时可能挂在 canonical 模型上（读 Owner 会抛），兜住返回 0。</summary>
    private static decimal BurnedCount(CardModel card)
    {
        try
        {
            return PileType.Exhaust.GetPile(card.Owner).Cards.Count();
        }
        catch
        {
            return 0m;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        System.ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.CalculatedDamage)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2m);   // 8 → 10
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);   // 4 → 5
    }
}
