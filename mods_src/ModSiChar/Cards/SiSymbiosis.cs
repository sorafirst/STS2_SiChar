using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 同气连枝：1 费 / 罕见 / 能力 / 自身。
/// 每回合第一次让某个化物获得层数时，让另一个随机化物也获得 1 层。升级只减费（1 → 0）。
/// </summary>
public sealed class SiSymbiosis : SiCardModel
{
    public SiSymbiosis()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { SiMinionCard.KeywordTip() };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiSymbiosisPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
