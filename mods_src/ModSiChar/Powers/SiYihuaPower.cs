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
/// 移花接木的提示位：本回合你对**目标**每造成 1 次伤害，写意 Amount 层。回合结束自动移除。
/// 目标由卡牌打出时写进 Target。
/// </summary>
public sealed class SiYihuaPower : CustomPowerModel
{
    public Creature? Target { get; set; }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_yihua_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_yihua_big.png";

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (Owner?.Player == null || dealer == null || dealer != Owner || Amount <= 0m)
        {
            return;
        }

        if (Target == null || target != Target)
        {
            return;
        }

        Flash();
        await SiWriteIntent.Add(choiceContext, Owner.Player, Amount, cardSource);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (Owner != null && participants != null && System.Linq.Enumerable.Contains(participants, Owner))
        {
            await PowerCmd.Remove(this);
        }
    }
}
