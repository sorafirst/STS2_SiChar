using BaseLib.Abstracts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Powers;

/// <summary>
/// 解燥：能力本体。回合开始扫一次手牌，有合法牌才弹窗，弹窗可取消（Cancelable + RequireManualConfirmation：
/// 后者必须显式打开，否则手牌只剩 1 张候选时引擎会自动选中，等于强制消耗）。
/// 合法牌：默认只吃状态 / 诅咒；总层数 ≥ 3 放宽到任意一张。
/// ≥ 6 消耗后抽 1；≥ 10 每回合第一次消耗时 +1 能量（能量在消耗之后给，当回合就能用）。
/// </summary>
public sealed class SiQuenchPower : SiMinionPower
{
    private bool _gainedEnergyThisTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_quench_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_quench_big.png";

    private int Total => TotalStacks;

    /// <summary>回合刚开、手牌未抽时把手牌选择权状态复位。</summary>
    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        _gainedEnergyThisTurn = false;
        return Task.CompletedTask;
    }

    /// <summary>
    /// 真正的触发点在 AfterSideTurnStart：CombatManager 的顺序是
    /// BeforeSideTurnStart → SetupPlayerTurn（抽手牌 + 回能量）→ AfterSideTurnStart。
    /// 挂在 Before 时手牌为空，永远扫不到候选。
    /// </summary>
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner?.Player == null || player != Owner.Player)
        {
            return;
        }

        bool anyCard = Total >= 3;
        List<CardModel> candidates = CardPile
            .GetCards(Owner.Player, PileType.Hand)
            .Where(card => Matches(card, anyCard))
            .ToList();
        int handCount = CardPile.GetCards(Owner.Player, PileType.Hand).Count();
        Log.Info($"[SiChar] quench turnStart stacks={Total} hand={handCount} candidates={candidates.Count} anyCard={anyCard}");
        if (candidates.Count == 0)
        {
            return;
        }

        // MinSelect = 0：选择器可以不选任何牌直接确认（或直接取消），即"不消耗"是合法结果。
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 0, 1)
        {
            Cancelable = true,
            RequireManualConfirmation = true,
        };
        IEnumerable<CardModel> picked = await CardSelectCmd.FromHand(
            choiceContext,
            Owner.Player,
            prefs,
            card => Matches(card, anyCard),
            this);

        CardModel chosen = picked?.FirstOrDefault();
        if (chosen == null)
        {
            return;
        }

        int total = Total;
        Flash();
        await CardCmd.Exhaust(choiceContext, chosen);

        if (total >= 6)
        {
            await CardPileCmd.Draw(choiceContext, 1, Owner.Player);
        }

        if (total >= 10 && !_gainedEnergyThisTurn)
        {
            _gainedEnergyThisTurn = true;
            await PlayerCmd.GainEnergy(1m, Owner.Player);
        }
    }

    private static bool Matches(CardModel card, bool anyCard)
    {
        if (card == null)
        {
            return false;
        }

        if (anyCard)
        {
            return true;
        }

        return card.Type == CardType.Curse || card.Type == CardType.Status;
    }
}
