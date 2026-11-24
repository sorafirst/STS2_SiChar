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
/// 画来（原拓印）：1 费 / 罕见 / 技能。
/// 不论在哪个牌堆，把所有化物牌放入手牌，然后写意 3（升级 5）。
/// </summary>
public sealed class SiRubbing : SiCardModel
{
    public SiRubbing() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar> { new IntVar("Stacks", 3m) };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> creas = new[]
            {
                PileType.Draw.GetPile(Owner),
                PileType.Discard.GetPile(Owner),
                PileType.Exhaust.GetPile(Owner),
            }
            .SelectMany(pile => pile.Cards)
            .Where(SiCreaUtil.IsCrea)
            .ToList();

        if (creas.Count > 0)
        {
            await CardPileCmd.Add(creas, PileType.Hand);
        }

        await SiWriteIntent.Add(choiceContext, Owner, DynamicVars["Stacks"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Stacks"].UpgradeValueBy(2m);
}
