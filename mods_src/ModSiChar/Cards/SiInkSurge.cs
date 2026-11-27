using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 墨涌：1 费 / 普通 / 技能 / 消耗。
/// 将弃牌堆的 1 张牌变化为随机化物牌；升级后改为「任选」化物牌。
/// </summary>
public sealed class SiInkSurge : SiCardModel
{
    public SiInkSurge() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    private int _chooseUpgraded;

    protected override bool IsPlayable => Owner == null || PileType.Discard.GetPile(Owner).Cards.Count > 0;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardModel? original = (await CardSelectCmd.FromCombatPile(
            choiceContext,
            PileType.Discard.GetPile(Owner),
            Owner,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1))).FirstOrDefault();

        if (original == null)
        {
            return;
        }

        if (IsUpgraded)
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
            return;
        }

        await SiCreaUtil.TransformToRandomCrea(Owner, original);
    }
}
