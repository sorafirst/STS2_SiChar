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
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>点睛之笔：1 费 / 稀有 / 技能。选择手牌中最多 1 张化物牌，使其获得重放 1（升级重放 2）。</summary>
public sealed class SiBrushTip : SiCardModel
{
    public SiBrushTip() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Replay", 1m),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    protected override bool IsPlayable => Owner == null || PileType.Hand.GetPile(Owner).Cards.Any(SiCreaUtil.IsCrea);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardModel? picked = (await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 0, 1),
            SiCreaUtil.IsCrea,
            this)).FirstOrDefault();

        if (picked == null)
        {
            return;
        }

        picked.BaseReplayCount += (int)DynamicVars["Replay"].BaseValue;
        CardCmd.Preview(picked);
    }

    protected override void OnUpgrade() => DynamicVars["Replay"].UpgradeValueBy(1m);   // 重放 1 → 2
}
