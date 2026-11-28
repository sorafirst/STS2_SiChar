#nullable enable
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Patches.Localization;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Powers;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 墨水：挂在敌人身上的独立水表，与墨痕分开显示，墨痕被清掉也不会带走它。
/// 墨痕每触发 1 层 +1，被绝笔/收笔一口气收回 N 层则 +N；施加墨痕不推进水表。
/// 满 5 点结算：-5，该敌人 +1 层易伤 +1 层虚弱，打出者手里生成 1 张墨壤；溢出逐次结算。
/// </summary>
public sealed class SiInkPoolPower : CustomPowerModel, IAddDumbVariablesToPowerDescription
{
    /// <summary>水表上限，满这么多点结算一次。</summary>
    public const int PoolSize = 5;

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_ink_pool_power_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_ink_pool_power_big.png";

    public void AddDumbVariablesToPowerDescription(LocString description)
    {
        description.Add("PoolSize", PoolSize.ToString());
    }

    /// <summary>往目标身上的水表加墨水，够 5 点就结算。收回 11 层会结算 2 次，余 1。</summary>
    public static async Task AddInk(PlayerChoiceContext choiceContext, Creature? target, int amount, Player? grantTo)
    {
        if (target == null || amount <= 0)
        {
            return;
        }

        string caller = string.Join(" | ", System.Environment.StackTrace
            .Split('\n')
            .Where(l => l.Contains("SiChar") || l.Contains("AddInk"))
            .Take(3)
            .Select(l => l.Trim()));
        MegaCrit.Sts2.Core.Logging.Log.Info($"[SiChar][ink] +{amount} ink -> {target.Name} :: {caller}");
        await PowerCmd.Apply<SiInkPoolPower>(choiceContext, target, amount, null, null);

        SiInkPoolPower? pool = target.GetPower<SiInkPoolPower>();
        while (pool != null && pool.Amount >= PoolSize)
        {
            pool.SetAmount(pool.Amount - PoolSize);
            await Resolve(choiceContext, target, grantTo);
            pool = target.GetPower<SiInkPoolPower>();
        }
    }

    private static async Task Resolve(PlayerChoiceContext choiceContext, Creature target, Player? grantTo)
    {
        await PowerCmd.Apply<VulnerablePower>(choiceContext, target, 1m, null, null);
        await PowerCmd.Apply<WeakPower>(choiceContext, target, 1m, null, null);

        if (grantTo != null)
        {
            await SiInkSoil.CreateInHand(grantTo);
        }
    }
}
