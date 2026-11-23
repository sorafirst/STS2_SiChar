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
/// 墨涌：1 费 / 普通 / 攻击 / 全体。
/// 对所有敌人造成 6（升级 8）点伤害，场上每有 1 个化物额外 +3（升级 +4）点。
///
/// 伤害必须走 CalculatedDamageVar（照本家 AshenStrike / PerfectedStrike 的写法）：
///   CalculationBase = 基础值、ExtraDamage = 每个化物的加值、CalculatedDamage = 两者合成后的「总伤害」。
/// 这样卡面 {CalculatedDamage:diff()} 会跟力量 / 虚弱 / 易伤 / 本能等一起刷新，
/// 而 DamageCmd.Attack(CalculatedDamageVar) 也会在结算时正常吃到这些修正 ——
/// 之前用 DamageVar.BaseValue 手算，卡面永远显示初始值，实际伤害也绕过了修正。
/// </summary>
public sealed class SiInkSurge : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CalculationBaseVar(6m),
        new ExtraDamageVar(3m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => MinionCount(card)),
    };

    /// <summary>描述里提到化物，悬停给出定义（与化物牌自身的悬停框一致）。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { SiMinionCard.KeywordTip() };

    public SiInkSurge()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
    }

    /// <summary>化物按 Power 实例数算；卡牌库/预览时可能挂在 canonical 模型上（读 Owner 会抛），兜住返回 0。</summary>
    private static decimal MinionCount(CardModel card)
    {
        try
        {
            return card.Owner?.Creature?.Powers.OfType<SiMinionPower>().Count() ?? 0;
        }
        catch
        {
            return 0;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.CalculatedDamage)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2m);
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);
    }
}
