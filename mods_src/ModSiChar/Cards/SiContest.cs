using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 画中争锋：0 费 / 罕见 / 技能 / 消耗。
/// 消耗 1 张燃料（息壤/墨壤）→ 写意 +3（升级 +4）。
/// 化物改版：原来给「随机一个化物」加层，现在直接叠全局写意。
/// </summary>
public sealed class SiContest : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 10m),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    public SiContest()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override bool IsPlayable => Owner == null || SiFuel.CanPay(Owner, 1, this);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await SiFuel.Pay(choiceContext, Owner, 1, this))
        {
            return;
        }

        await SiWriteIntent.Add(choiceContext, Owner, DynamicVars["Stacks"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Stacks"].UpgradeValueBy(4m);   // 10 → 14
}
