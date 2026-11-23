using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace SiChar.Powers;

/// <summary>
/// 蓄石（蓄石秘剂的场内那一半）：挂着它的角色每次回合开始时获得 8 层活力，共两次。
/// 层数就是「还剩几次」：2 → 第一次回合开始给活力并减到 1，第二次再给一次并减到 0（引擎自动移除）。
/// 活力（VigorPower）只对「自己打出的攻击」加成，所以这枚能力一般挂在玩家自己身上。
/// </summary>
public sealed class SiStoneElixirPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_potion_stone_elixir.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_potion_stone_elixir_big.png";

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        Creature? owner = Owner;
        if (owner == null || !participants.Contains(owner) || Amount <= 0)
        {
            return;
        }

        PlayerChoiceContext context = new BlockingPlayerChoiceContext();
        await PowerCmd.Apply<VigorPower>(context, owner, 8m, owner, null);
        await PowerCmd.ModifyAmount(context, this, -1m, null, null);
    }
}
