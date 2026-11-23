#nullable enable
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 回响：每回合你打出的第一张牌结算后，往手里放一份克隆 —— 本回合 0 费、带消耗。
/// 克隆走 CardModel.CreateClone（同一张牌的副本，不是卡池里的新实例），
/// 所以升级状态、强化后的数值都跟着走。
/// </summary>
public sealed class SiEchoPower : CustomPowerModel
{
    private bool _usedThisTurn;

    public override PowerType Type => PowerType.Buff;

    public override string CustomPackedIconPath => "res://SiChar/art/si_echo_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_echo_big.png";


    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner != null && player == Owner.Player)
        {
            _usedThisTurn = false;
        }
        await Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner?.Player == null || Amount <= 0m || _usedThisTurn)
        {
            return;
        }

        CardModel? played = cardPlay.Card;
        if (played == null || played.Owner != Owner.Player)
        {
            return;
        }

        // 回响自己就是本回合第一张牌：它结算完才挂上能力，不该把自己算进额度。
        if (played is SiEcho)
        {
            return;
        }

        _usedThisTurn = true;
        Flash();

        CardModel copy = played.CreateClone();
        copy.AddKeyword(CardKeyword.Exhaust);
        copy.EnergyCost.SetThisTurnOrUntilPlayed(0);
        await CardPileCmd.Add(copy, PileType.Hand, CardPilePosition.Top, this);
    }
}
