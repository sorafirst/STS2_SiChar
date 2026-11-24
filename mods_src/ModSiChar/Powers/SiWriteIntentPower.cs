using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Powers;

/// <summary>
/// 写意：化物体系唯一的「全局层数」。
///
/// 化物改版（v1.5.x）：原来 4 个化物各自挂 SiMinionPower、各自叠层，玩家抱怨「吃发牌、没操作感」；
/// 现在所有层数收成这一个 Counter，牌面写「写意 N」= 直接 +N 层，与储君的铸造同构。
/// 层数的去向由各张兑现牌自己读（墨涌/墨阵/机灵的伙计…）。
/// </summary>
public sealed class SiWriteIntentPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_write_intent_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_write_intent_big.png";

    /// <summary>统一的「写意 N」出口；N &lt;= 0 时什么都不做。</summary>
    public static async Task Add(PlayerChoiceContext choiceContext, Player? owner, decimal amount, CardModel? source)
    {
        if (owner?.Creature == null || amount <= 0m)
        {
            return;
        }

        await PowerCmd.Apply<SiWriteIntentPower>(choiceContext, owner.Creature, amount, owner.Creature, source);
    }
}

/// <summary>读全局写意层数的小工具（卡面数值与结算共用）。</summary>
public static class SiWriteIntent
{
    public static decimal Of(Player? player)
    {
        try
        {
            SiWriteIntentPower? power = player?.Creature?.GetPower<SiWriteIntentPower>();
            return power?.Amount ?? 0m;
        }
        catch
        {
            return 0m;
        }
    }

    public static Task Add(PlayerChoiceContext choiceContext, Player? player, decimal amount, CardModel? source)
    {
        return SiWriteIntentPower.Add(choiceContext, player, amount, source);
    }
}
