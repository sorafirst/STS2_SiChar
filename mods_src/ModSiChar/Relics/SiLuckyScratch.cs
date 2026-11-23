using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace SiChar.Relics;

/// <summary>
/// 宏运连连乐·福气款：罕见遗物。获得时随机给出金币：50 / 100 / 300，概率 20% / 50% / 30%（不写在卡面）。
/// 用 Owner.PlayerRng.NonCombatGeneration —— 拾取发生在战斗外，走本家的「非战斗生成」随机流，
/// 不碰战斗 RNG，联机时每个玩家各自掷自己的奖励流。
/// </summary>
public sealed class SiLuckyScratch : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool HasUponPickupEffect => true;

    public override string PackedIconPath => "res://SiChar/art/si_relic_lucky_scratch.png";

    protected override string PackedIconOutlinePath => "res://SiChar/art/si_relic_lucky_scratch_outline.png";

    protected override string BigIconPath => "res://SiChar/art/si_relic_lucky_scratch_big.png";

    public SiLuckyScratch() : base(false)
    {
    }

    public override async Task AfterObtained()
    {
        if (Owner == null)
        {
            return;
        }

        double roll = Owner.PlayerRng.NonCombatGeneration.NextDouble();
        decimal gold = roll < 0.2 ? 50m : (roll < 0.7 ? 100m : 300m);

        Flash();
        await PlayerCmd.GainGold(gold, Owner);
    }
}
