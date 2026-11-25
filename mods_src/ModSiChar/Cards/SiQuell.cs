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
/// 镇渊：2 费 / 稀有 / 攻击 / 全体敌人。
/// 把手里所有息壤一次性消耗掉，每消耗 1 张，就对全体敌人造成【Amount】点伤害 —— 段数就是张数，没有额外的基础段。
/// 手里没有息壤时不可打出（IsPlayable 变灰）：否则 2 费等于空放，且与"消耗掉的张数决定段数"的读法自相矛盾。
///
/// 段数用 WithHitCount(hits)，一次调用、多段结算，走原生 `DamageCmd` 的群攻路径（同 AshenStrike/KnifeTrap）。
/// 先结算消耗、再结算伤害：消耗会触发「禁区」这类"每消耗 1 张息壤"的监听，顺序必须跟文案一致。
/// </summary>
public sealed class SiQuell : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(12m, ValueProp.Move),
    };

    public SiQuell()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    /// <summary>手牌里现存的息壤（快照后再逐个消耗，避免边遍历边改集合）。</summary>
    private List<SiXirang> Fuels()
    {
        try
        {
            if (Owner == null || CombatState == null)
            {
                return new List<SiXirang>();
            }

            return CardPile.GetCards(Owner, PileType.Hand).OfType<SiXirang>().ToList();
        }
        catch (Exception)
        {
            // 图鉴 / 卡牌库里是 canonical 模型，读 Owner / CombatState 就会抛；按「没有燃料」处理。
            return new List<SiXirang>();
        }
    }

    protected override bool IsPlayable => Fuels().Count > 0;

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay, "cardPlay");

        List<SiXirang> fuels = Fuels();
        foreach (SiXirang fuel in fuels)
        {
            await CardCmd.Exhaust(choiceContext, fuel);
        }

        int hits = fuels.Count;
        if (hits <= 0)
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .WithHitCount(hits)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);   // 12 → 14
    }
}
