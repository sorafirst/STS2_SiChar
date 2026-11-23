using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 点睛之笔：1 费 / 罕见 / 技能 / 自身。
/// 不再消耗息壤，直接给「最新打出的化物」加 1 层（升级 2）。
/// 局外红利：该化物若已是 3 阶，加层再 +1（走 SiMinionPower.WithBonus）。
/// 场上没有化物时不可打出（变灰）。
/// </summary>
public sealed class SiBrushTip : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 1m),
    };

    /// <summary>描述里提到化物，悬停给出定义（与化物牌自身的悬停框一致）。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { SiMinionCard.KeywordTip() };

    public SiBrushTip()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override bool IsPlayable => SiMinionRegistry.GetLast(Owner) != null;

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        SiMinionPower target = SiMinionRegistry.GetLast(Owner);
        if (target == null)
        {
            return;
        }

        target.AddStacks(target.WithBonus(DynamicVars["Stacks"].IntValue));
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Stacks"].UpgradeValueBy(1m);
    }
}
