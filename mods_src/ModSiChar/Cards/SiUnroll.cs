using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>展卷：1 费 / 罕见 / 能力。每打出 3（升级 2）张化物牌，回复 1 点能量。</summary>
public sealed class SiUnroll : SiCardModel
{
    public SiUnroll() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 3m),
        new EnergyVar(1),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiUnrollPower>() };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int threshold = DynamicVars["Stacks"].IntValue;
        SiUnrollPower? existing = Owner.Creature.GetPower<SiUnrollPower>();
        if (existing != null)
        {
            existing.AddCounter(threshold);   // 已有一张展卷：叠加一个独立倒计时
            return;
        }

        SiUnrollPower? power = await PowerCmd.Apply<SiUnrollPower>(
            choiceContext, Owner.Creature, threshold, Owner.Creature, this);

        power?.AddCounter(threshold);
    }

    protected override void OnUpgrade() => DynamicVars["Stacks"].UpgradeValueBy(-1m);   // 3 → 2
}
