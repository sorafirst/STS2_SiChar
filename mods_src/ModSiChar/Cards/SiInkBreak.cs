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
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 破墨：1 费 / 普通 / 攻击 / 任意敌人。造成 7（10）点伤害；目标带墨痕时额外 4（5）点。
/// 判定在打出瞬间做一次，所以它自己不会先消耗墨痕再谈条件 —— 加伤与扣层互不干扰。
/// </summary>
public sealed class SiInkBreak : SiCardModel
{
    public SiInkBreak() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(8m, ValueProp.Move)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        // 同「起笔」：走真正的攻击指令，才会触发攻击相关钩子与出手特效。
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    /// <summary>
    /// 场上任意敌人身上带着墨痕时，这张牌费用为 0。
    /// 不看具体选中谁：引擎在选目标之前就要算出费用，而破墨只有在有墨痕在场时才有这个折扣，
    /// 所以「场上存在墨痕」和「你打算打的那个人有墨痕」在实际对局里等价。
    /// </summary>
    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (!ReferenceEquals(card, this) || originalCost <= 0m)
        {
            return false;
        }

        if (!AnyEnemyHasInkMark())
        {
            return false;
        }

        modifiedCost = 0m;
        return true;
    }

    private bool AnyEnemyHasInkMark()
    {
        var enemies = Owner?.Creature?.CombatState?.HittableEnemies;
        if (enemies == null)
        {
            return false;
        }

        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] != null && enemies[i].GetPower<SiInkMarkPower>() != null)
            {
                return true;
            }
        }

        return false;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
