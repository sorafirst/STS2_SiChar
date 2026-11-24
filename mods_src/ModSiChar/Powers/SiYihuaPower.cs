using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace SiChar.Powers;

/// <summary>
/// 移花接木的提示位（纯展示，和猎手的「勒紧」一样挂在能力栏）：
/// 本回合你每对目标造成过 1 次伤害，写意 Amount 层。回合结束自动移除。
/// </summary>
public sealed class SiYihuaPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_yihua_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_yihua_big.png";

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (Owner != null && participants != null && System.Linq.Enumerable.Contains(participants, Owner))
        {
            await PowerCmd.Remove(this);
        }
    }
}
