using BaseLib.Abstracts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Powers;

/// <summary>
/// 存禄：能力本体。全部效果只看 TotalStacks（预置层 + 加速层），不看卡面阶位。
/// 触发阶段：AfterPlayerTurnStart（CombatManager.cs:923，回能量与抽牌之后）→ 格挡覆盖整个玩家回合与敌方回合。
/// 格挡走 ValueProp.Unpowered，不吃敏捷，避免与防御牌互相放大。
/// 未达 6 层时格挡 = BaseValue（升级 2→3）+ 总层数；≥ 6 时按规格固定 2 + 总层数×2。
///
/// ≥ 3 的"获得格挡时抽 1"：AfterBlockGained 不带 PlayerChoiceContext（原版 BeaconOfHopePower 同款签名），
/// 所以只能先记标记，在下一个带上下文的钩子里结算：AfterCardPlayed（防御牌给的格挡当次就抽）
/// 与 BeforeSideTurnEndEarly（存禄自己发的格挡）。每回合只抽一次。
///
/// ≥ 10 的"保留格挡"借用原版壁垒（BarricadePower）：引擎没有"只保留到下回合"的开关，
/// 存禄一旦上场不会自己下场，语义等价；代价是存禄被移除后保留效果仍在。
/// </summary>
public sealed class SiFortunePower : SiMinionPower
{
    private bool _drewThisTurn;
    private bool _pendingDraw;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

/// <summary>悬停里显示的当前格挡：≥6 层固定 2 + 层数×2，否则 BaseValue + 层数。</summary>
    protected override int ValueForDescription
    {
        get
        {
            int total = TotalStacks;
            return total >= 6 ? 2 + total * 2 : BaseValue + total;
        }
    }

    public override string CustomPackedIconPath => "res://SiChar/art/si_fortune_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_fortune_big.png";

    private int Total => TotalStacks;

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side == CombatSide.Player && participants.Contains(Owner))
        {
            _drewThisTurn = false;
        }

        return Task.CompletedTask;
    }

    public override Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel cardSource)
    {
        if (creature == Owner && Total >= 3 && amount >= 1m && !_drewThisTurn)
        {
            _pendingDraw = true;
        }

        return Task.CompletedTask;
    }

    /// <summary>卡牌打完后是最近的一个带上下文的钩子：把"获得格挡"攒下的抽牌在这里结算。</summary>
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await FlushPendingDraw(choiceContext);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner?.Player == null || player != Owner.Player)
        {
            return;
        }

        int total = Total;
        // ≥ 6 按规格固定 2 + 层数×2；未到阈值才吃升级的基础值（2 / 3）。
        decimal block = total >= 6 ? 2m + total * 2m : BaseValue + total;

        Flash();
        await CreatureCmd.GainBlock(Owner, block, ValueProp.Unpowered, null);

        if (total >= 10 && Owner.GetPower<BarricadePower>() == null)
        {
            await PowerCmd.Apply<BarricadePower>(choiceContext, Owner, 1m, Owner, null, silent: true);
        }

        await FlushPendingDraw(choiceContext);
    }

    private async Task FlushPendingDraw(PlayerChoiceContext choiceContext)
    {
        if (!_pendingDraw || _drewThisTurn || Owner?.Player == null)
        {
            return;
        }

        _pendingDraw = false;
        _drewThisTurn = true;
        Flash();
        await CardPileCmd.Draw(choiceContext, 1, Owner.Player);
    }
}
