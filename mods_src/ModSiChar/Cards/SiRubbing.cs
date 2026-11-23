#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 拓印：1 费 / 罕见 / 技能 / 任意敌人。
/// 对目标以外的所有敌人施加「目标身上的墨痕层数」。
/// 是墨痕流的横向铺开手段：先在一名敌人身上堆层，再一次性复印给全场。
/// 只是施加，不清空原目标的墨痕；配浓墨时每个被施加的目标各多 1 层。
/// </summary>
public sealed class SiRubbing : SiCardModel
{
    public SiRubbing() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new PowerVar<SiInkMarkPower>("InkMark", 1m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        // 先给目标本体落 2 层，再把「目标此刻的层数」复印给其他敌人。
        await SiInk.Apply(choiceContext, cardPlay.Target, DynamicVars["InkMark"].BaseValue, this);

        int stacks = SiInk.Stacks(cardPlay.Target);
        if (stacks <= 0)
        {
            return;
        }

        IReadOnlyList<Creature> enemies = Owner.Creature?.CombatState?.HittableEnemies ?? Array.Empty<Creature>();
        foreach (Creature enemy in enemies)
        {
            if (!enemy.IsAlive || ReferenceEquals(enemy, cardPlay.Target))
            {
                continue;
            }

            await SiInk.Apply(choiceContext, enemy, stacks, this);
        }
    }

    protected override void OnUpgrade() => DynamicVars["InkMark"].UpgradeValueBy(1m);
}
