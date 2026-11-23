using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Cards;

namespace SiChar.Relics;

/// <summary>
/// 简易镇痛药膏：罕见遗物。每消耗 1 张燃料（息壤 / 墨壤）获得 2 点格挡。
/// 挂 AfterCardExhausted：引擎在「因为付代价而消耗」和「卡牌自然消耗」时都会发这个事件，
/// 我们只认燃料牌（SiFuel.IsFuel），别的手牌被消耗不会触发。
/// </summary>
public sealed class SiPainOintment : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override string PackedIconPath => "res://SiChar/art/si_relic_pain_ointment.png";

    protected override string PackedIconOutlinePath => "res://SiChar/art/si_relic_pain_ointment_outline.png";

    protected override string BigIconPath => "res://SiChar/art/si_relic_pain_ointment_big.png";

    public SiPainOintment() : base(false)
    {
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (Owner?.Creature == null || card == null || !SiFuel.IsFuel(card))
        {
            return;
        }

        Flash();
        await CreatureCmd.GainBlock(Owner.Creature, 2m, ValueProp.Unpowered, null);
    }
}
