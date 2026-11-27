#nullable enable
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Powers;

/// <summary>
/// 浓墨：本回合第一张施加墨痕的牌，对每个目标额外施加 1 层。
///
/// 「第一张」按牌算，不按目标算：AoE 式的施加（拓印）对每个敌人各加 1 层，
/// 但换一张牌就不再给 —— 所以这里记住的是那张牌本身（_activeCard），
/// 这张牌结算完（AfterCardPlayed）才把本回合的额度用掉。
/// 回合起点复位放在 AfterPlayerTurnStart，与过载同一套时序。
/// </summary>
public sealed class SiDenseInkPower : CustomPowerModel
{
    private CardModel? _activeCard;

    public bool UsedThisTurn { get; private set; }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override string CustomPackedIconPath => "res://SiChar/art/si_dense_ink_power_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_dense_ink_power_big.png";

    /// <summary>这张牌该不该多施加 1 层。同一张牌对多个目标重复调用都返回 true。</summary>
    public bool TryGrant(CardModel? card)
    {
        // 改版：每一次赋予墨痕都额外 +1 层，不再限制「每回合第一张」。
        if (card == null)
        {
            return false;
        }

        if (_activeCard == null)
        {
            _activeCard = card;
            return true;
        }

        return ReferenceEquals(_activeCard, card);
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != null && ReferenceEquals(cardPlay.Card, _activeCard))
        {
            _activeCard = null;
            UsedThisTurn = true;
        }

        return Task.CompletedTask;
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != null && player == Owner?.Player)
        {
            _activeCard = null;
            UsedThisTurn = false;
        }

        return Task.CompletedTask;
    }
}
