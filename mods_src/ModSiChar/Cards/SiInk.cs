#nullable enable
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 墨痕的统一出入口。
/// 所有施加都要走这里，浓墨（每回合第一张施加墨痕的牌 +1 层）才不会漏判；
/// 直接 PowerCmd.Apply&lt;SiInkMarkPower&gt; 会绕掉浓墨。
/// </summary>
public static class SiInk
{
    /// <summary>对目标施加墨痕，自动叠加浓墨的额外层数。施加只堆弹药，不推进墨水水表。</summary>
    public static async Task Apply(PlayerChoiceContext choiceContext, Creature? target, decimal amount, CardModel? source)
    {
        if (target == null || amount <= 0m)
        {
            return;
        }

        decimal total = amount;

        // 浓墨：同一张牌对多个目标都加，但换一张牌就不再给。
        SiDenseInkPower? dense = source?.Owner?.Creature?.GetPower<SiDenseInkPower>();
        if (dense != null && dense.TryGrant(source))
        {
            total += 1m;
        }

        await PowerCmd.Apply<SiInkMarkPower>(choiceContext, target, total, source?.Owner?.Creature, source);
    }

    /// <summary>目标身上现有墨痕层数（取整，没有就是 0）。</summary>
    public static int Stacks(Creature? target)
    {
        SiInkMarkPower? ink = target?.GetPower<SiInkMarkPower>();
        return ink == null || ink.Amount <= 0m ? 0 : (int)ink.Amount;
    }

    /// <summary>
    /// 清空目标身上的墨痕，返回清掉的层数。
    /// 收回同样会灌墨水（绝笔/收笔一口气换成水表），所以必须先把层数折成墨水再移除能力：
    /// 墨水是独立能力，先折成墨水再移除墨痕，结算顺序才读得懂。
    /// grantTo 是打出这张牌的玩家，墨壤生成到他手里；敌人自己互相消耗时传 null。
    /// </summary>
    public static async Task<int> Consume(PlayerChoiceContext choiceContext, Creature? target, Player? grantTo = null)
    {
        SiInkMarkPower? ink = target?.GetPower<SiInkMarkPower>();
        if (ink == null || ink.Amount <= 0m)
        {
            return 0;
        }

        int stacks = (int)ink.Amount;
        await SiInkPoolPower.AddInk(choiceContext, target, stacks, grantTo);
        await PowerCmd.Remove(ink);
        return stacks;
    }
}
