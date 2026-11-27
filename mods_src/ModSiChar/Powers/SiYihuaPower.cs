using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 移花接木的标记：挂在**敌人身上**（debuff 位）。
/// 本回合祀对这个敌人每造成 1 次伤害，写意 Amount 层；我方回合结束时移除。
/// </summary>
public sealed class SiYihuaPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_yihua_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_yihua_big.png";

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (Owner == null || Amount <= 0m || target != Owner)
        {
            return;
        }

        // 只认祀打出来的伤害。
        if (dealer?.Player?.Character == null)
        {
            return;
        }

        if (!string.Equals(dealer.Player.Character.GetType().Name, "SiCharacter", System.StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        Flash();
        await SiWriteIntent.Add(choiceContext, dealer.Player, Amount, cardSource);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player)
        {
            await PowerCmd.Remove(this);
        }
    }
}
