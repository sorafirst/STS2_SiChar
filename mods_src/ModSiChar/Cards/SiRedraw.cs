using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 重绘：0 费 / 普通 / 技能 / 自身。
/// 手牌中有化物牌 → 选 1 张变化为任意化物牌，然后写意 3（升级 5）；
/// 手牌中没有化物牌 → 只获得写意。
/// </summary>
public sealed class SiRedraw : SiCardModel
{
    public SiRedraw() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 5m),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        bool hasCrea = PileType.Hand.GetPile(Owner).Cards.Any(SiCreaUtil.IsCrea);

        if (hasCrea)
        {
            CardModel? original = (await CardSelectCmd.FromHand(
                choiceContext,
                Owner,
                new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1),
                SiCreaUtil.IsCrea,
                this)).FirstOrDefault();

            if (original != null)
            {
                CardModel? target = (await CardSelectCmd.FromSimpleGrid(
                    choiceContext,
                    SiCreaUtil.Candidates(Owner),
                    Owner,
                    new CardSelectorPrefs(new LocString("cards", "SICHAR-SI_CREA_TRANSFORM_PROMPT"), 1))).FirstOrDefault();

                if (target is SiCadence) await CardCmd.TransformTo<SiCadence>(original);
                else if (target is SiFortune) await CardCmd.TransformTo<SiFortune>(original);
                else if (target is SiQuench) await CardCmd.TransformTo<SiQuench>(original);
                else if (target is SiStratagem) await CardCmd.TransformTo<SiStratagem>(original);
            }
        }

        await SiWriteIntent.Add(choiceContext, Owner, DynamicVars["Stacks"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Stacks"].UpgradeValueBy(3m);   // 5 → 8
}
