#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 墨染的能力本体：每个我方回合开始时，给所有可命中的敌人各施加 Amount 层墨痕。
///
/// 时序挂在 AfterPlayerTurnStart（与 过载 / 浓墨 同一钩子，在抽牌与回能量之后），
/// 所以这一回合开头新铺的墨痕一定吃得到本回合的攻击牌。
///
/// 施加一律走 SiInk.Apply，来源传 null —— 这是能力触发、不是打出某张牌，
/// 不该消耗 浓墨 的「每回合第一张牌」额度。
/// </summary>
public sealed class SiInkDyePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_ink_dye_power_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_ink_dye_power_big.png";

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner == null || player == null || player != Owner.Player || Amount <= 0m)
        {
            return;
        }

        // 先快照再遍历：施加墨痕会改动 Power 列表，边遍历边施加会抛集合已修改。
        Creature[] enemies = (Owner.CombatState?.HittableEnemies ?? Array.Empty<Creature>()).ToArray();
        if (enemies.Length == 0)
        {
            return;
        }

        Flash();
        foreach (Creature enemy in enemies)
        {
            await SiInk.Apply(choiceContext, enemy, Amount, null);
        }
    }
}
