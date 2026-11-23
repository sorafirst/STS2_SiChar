using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 泼墨成雨：2 费 / 稀有 / 技能 / 自身，消耗。
/// 场上所有化物各加 3 层（升级 5），每张各自叠加自己的局外红利（3 阶 +1）。
/// 没有化物时不可打出，避免花 2 费放空炮。
/// </summary>
public sealed class SiInkDownpour : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 3m),
    };

    /// <summary>描述里提到化物，悬停给出定义（与化物牌自身的悬停框一致）。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { SiMinionCard.KeywordTip() };

    public SiInkDownpour()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    /// <summary>自带消耗：打出后进消耗堆（原生写法见 Adrenaline.cs:22）。</summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword> { CardKeyword.Exhaust };

    protected override bool IsPlayable => SiMinionRegistry.All(Owner).Count > 0;

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int baseStacks = DynamicVars["Stacks"].IntValue;
        foreach (SiMinionPower power in SiMinionRegistry.All(Owner))
        {
            power.AddStacks(power.WithBonus(baseStacks));
        }

        return Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Stacks"].UpgradeValueBy(2m);
    }
}
