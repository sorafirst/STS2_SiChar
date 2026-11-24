using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 修补：1 费 / 稀有 / 技能 / 自身。
/// 消耗三个牌堆里的全部墨壤，每张给 3 层写意（升级 4）。
/// 化物改版：原来「每层化物 +3」，现在把墨壤直接换算成写意。
/// </summary>
public sealed class SiMend : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 3m),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    public SiMend() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        IEnumerable<CardModel> inkSoils = new[]
            {
                PileType.Hand.GetPile(Owner),
                PileType.Discard.GetPile(Owner),
                PileType.Draw.GetPile(Owner),
            }
            .SelectMany(pile => pile.Cards)
            .Where(card => card is SiInkSoil)
            .ToList();

        int count = 0;
        foreach (CardModel card in inkSoils)
        {
            await CardCmd.Exhaust(choiceContext, card);
            count++;
        }

        if (count <= 0)
        {
            return;
        }

        await SiWriteIntent.Add(choiceContext, Owner, count * DynamicVars["Stacks"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Stacks"].UpgradeValueBy(1m);
}
