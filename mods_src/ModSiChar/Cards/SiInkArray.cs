using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 墨阵：1 费 / 普通 / 技能 / 自身。获得 8 点格挡，然后获得 4 层写意。
/// 化物改版：原本按「化物个数」加格挡，现在固定 8 格挡 + 写意 4。
/// </summary>
public sealed class SiInkArray : SiCardModel
{
    public SiInkArray()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new BlockVar(8m, ValueProp.Move),
        new IntVar("WriteIntent", 4m),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await SiWriteIntent.Add(choiceContext, Owner, DynamicVars["WriteIntent"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);             // 8 → 11
        DynamicVars["WriteIntent"].UpgradeValueBy(1m);    // 4 → 5
    }
}
