using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>一气呵成的计数：接下来 Amount 张化物牌费用为 0，打出后递减，归零即移除。</summary>
public sealed class SiFlowPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_flow_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_flow_big.png";

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (Owner?.Player == null || Amount <= 0m)
        {
            return false;
        }

        if (!SiCreaUtil.IsCrea(card) || card.Owner != Owner.Player)
        {
            return false;
        }

        modifiedCost = 0m;
        return true;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card == null || !SiCreaUtil.IsCrea(cardPlay.Card) || Owner?.Player == null)
        {
            return;
        }

        if (Amount <= 1m)
        {
            await PowerCmd.Remove(this);
            return;
        }

        await PowerCmd.Decrement(this);
    }
}
