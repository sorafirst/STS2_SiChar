using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Relics;

/// <summary>
/// 枢壤仪·扩容Ⅱ型：欧罗巴斯之触把枢壤仪换成的升级版，第一回合给 3 张息壤而不是 1 张。
/// 只能通过 TouchOfOrobas 获得（见 SiShuRang.GetUpgradeReplacement），不进商店/宝箱：
/// RelicGrabBag 只抽 Common/Uncommon/Rare/Shop（game_decomp/src/Core/Runs/RelicGrabBag.cs:16-22），
/// Starter 稀有度天然被过滤掉。
/// </summary>
public sealed class SiShuRangMk2 : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override bool ShowCounter => false;

    public SiShuRangMk2() : base(false)
    {
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature) || Owner.PlayerCombatState == null || Owner.PlayerCombatState.TurnNumber > 1)
        {
            return;
        }

        Flash();
        // 连续三次入牌：SiXirang.CreateInHand 每次都是新的可变更副本（card.CreateClone），不会互相顶掉。
        for (int i = 0; i < 3; i++)
        {
            await SiXirang.CreateInHand(Owner);
        }
    }
}
