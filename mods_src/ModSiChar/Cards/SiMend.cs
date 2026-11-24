using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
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
/// 修补：1 费 / 稀有 / 技能。
/// 移除所有敌人身上的墨痕，每移除 1 层，写意 2（升级 3）。
/// </summary>
public sealed class SiMend : SiCardModel
{
    public SiMend() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar> { new IntVar("Stacks", 2m) };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int removed = 0;

        foreach (MegaCrit.Sts2.Core.Entities.Creatures.Creature enemy in CombatState.HittableEnemies)
        {
            SiInkMarkPower? mark = enemy.GetPower<SiInkMarkPower>();
            if (mark == null || mark.Amount <= 0m)
            {
                continue;
            }

            removed += (int)mark.Amount;
            await PowerCmd.Remove(mark);
        }

        if (removed <= 0)
        {
            return;
        }

        await SiWriteIntent.Add(choiceContext, Owner, removed * DynamicVars["Stacks"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Stacks"].UpgradeValueBy(1m);
}
