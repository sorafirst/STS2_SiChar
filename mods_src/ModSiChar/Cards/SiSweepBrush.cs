#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 横剑走笔：2 费 / 稀有 / 技能 / 全体。
/// 给所有敌人 2（3）层墨痕，然后把墨痕的额外伤害全部兑现一遍，且不扣层数。
/// 兑现口径：每个敌人按它的层数挨这么多次 4（6）点伤害 —— 层数就是连击数，
/// 与普通攻击「打一次只吃 1 层」不同，这张是把整叠墨一次挥掉但层数原样留着。
/// 所以它是墨痕流的「引爆器」：铺得越厚越炸，炸完还能接着铺。
/// </summary>
public sealed class SiSweepBrush : SiCardModel
{
    public SiSweepBrush() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => Array.Empty<CardKeyword>();

    /// <summary>卡面不再挂「墨痕」词条（去掉顶部那行），但悬停仍然给出说明。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromKeyword(SiKeywords.InkMark) };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new PowerVar<SiInkMarkPower>("InkMark", 3m),
        new DamageVar(6m, ValueProp.Move),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Creature[] enemies = (CombatState?.HittableEnemies ?? Array.Empty<Creature>()).ToArray();

        foreach (Creature enemy in enemies)
        {
            await SiInk.Apply(choiceContext, enemy, DynamicVars["InkMark"].BaseValue, this);
        }

        // 兑现伤害：层数就是连击数，这一路只「读」墨痕，不扣层也不进墨池。
        // 走 Unpowered 是为了让 SiInkMarkPower.ModifyDamageAdditive 不介入：
        // 一旦被当成普通攻击，它会吃掉 1 层并把这次伤害锁死。
        // 墨魅的加伤因此在这里手动补进单段伤害。
        decimal perHit = DynamicVars.Damage.BaseValue + SiInkMarkPower.GrindBonus(Owner?.Creature);
        foreach (Creature enemy in enemies)
        {
            int stacks = SiInk.Stacks(enemy);
            if (stacks <= 0 || enemy.IsDead)
            {
                continue;
            }

            for (int hit = 0; hit < stacks && !enemy.IsDead; hit++)
            {
                await CreatureCmd.Damage(choiceContext, enemy, perHit, ValueProp.Move | ValueProp.Unpowered, this, cardPlay);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["InkMark"].UpgradeValueBy(1m);   // 3 → 4
        
    }
}
