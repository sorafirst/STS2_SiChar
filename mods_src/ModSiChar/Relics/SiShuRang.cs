using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Relics;

/// <summary>
/// 枢壤仪：每场战斗第一回合开始时，把一张息壤塞进手牌（起手即有材料）。
/// 时机取 AfterSideTurnStart + TurnNumber <= 1，和原版 BigHat 一致：
/// 此刻手牌已经抽完，塞进去的牌不会被后续洗牌卷走。
/// </summary>
public sealed class SiShuRang : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override bool ShowCounter => false;

    public SiShuRang() : base(false)
    {
    }

    /// <summary>
    /// BaseLib 的 StarterUpgradePatches（BaseLib.decompiled.cs:22684）会先问自定义遗物要替换成谁：
    /// 返回非 null 就用它，返回 null 才回落到原版的 Circlet。欧罗巴斯之触因此把枢壤仪换成扩容Ⅱ型。
    /// </summary>
    public override RelicModel GetUpgradeReplacement()
    {
        return ModelDb.Relic<SiShuRangMk2>().ToMutable();
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature) || Owner.PlayerCombatState == null || Owner.PlayerCombatState.TurnNumber > 1)
        {
            return;
        }

        Flash();
        await SiXirang.CreateInHand(Owner);
    }
}
