using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Powers;

/// <summary>
/// 运筹：你的能力牌费用 -1。数值写在钩子里、不写在卡上，
/// 所以多张运筹叠加时层数无关（每层都 -1）—— 与 FreePowerPower 的写法一致，
/// 用 Late 钩子，保证在其它「设为 0 费」的全局效果之后结算，不会把 0 费抬高。
/// </summary>
public sealed class SiTacticsPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_tactics_power_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_tactics_power_big.png";

    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card == null || Owner?.Player == null || card.Owner != Owner.Player)
        {
            return false;
        }

        if (card.Type != CardType.Power || originalCost <= 0m)
        {
            return false;
        }

        PileType? pile = card.Pile?.Type;
        if (pile != PileType.Hand && pile != PileType.Play)
        {
            return false;
        }

        modifiedCost = System.Math.Max(0m, originalCost - Amount);
        return true;
    }
}
