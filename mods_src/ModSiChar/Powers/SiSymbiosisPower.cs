#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace SiChar.Powers;

/// <summary>
/// 同气连枝：每回合第一次让某个化物获得层数时，让另一个随机化物也获得 1 层。
/// 触发点在 SiMinionPower.AddStacks 末尾（加速牌路径）；预置层数走 SeedStacks，不触发 ——
/// 否则刚打出化物就白送 1 层，等于把加速牌的价值抹平。
/// 递归安全：UsedThisTurn 在派发前就置 true，被派发的那个化物再加层时直接返回。
/// </summary>
public sealed class SiSymbiosisPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override string CustomPackedIconPath => "res://SiChar/art/si_symbiosis_power_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_symbiosis_power_big.png";

    private bool _usedThisTurn;

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        _usedThisTurn = false;
        return Task.CompletedTask;
    }

    /// <summary>由 SiMinionPower.AddStacks 在加层之后调用。</summary>
    public static void Notify(Creature? owner, SiMinionPower source)
    {
        if (owner == null)
        {
            return;
        }

        SiSymbiosisPower? power = owner.GetPower<SiSymbiosisPower>();
        if (power == null || power._usedThisTurn)
        {
            return;
        }

        List<SiMinionPower> others = owner.Powers
            .OfType<SiMinionPower>()
            .Where(m => !ReferenceEquals(m, source))
            .ToList();
        if (others.Count == 0)
        {
            return;
        }

        // 先上锁再派发：被派发的化物调用 AddStacks 时会重新进 Notify，靠这把锁立刻返回。
        power._usedThisTurn = true;

        Player? player = owner.Player;
        SiMinionPower target = player != null
            ? player.RunState.Rng.CombatTargets.NextItem(others)
            : others[0];
        target?.AddStacks(1);
    }
}
