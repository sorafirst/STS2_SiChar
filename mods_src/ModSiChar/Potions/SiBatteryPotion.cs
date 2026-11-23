using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Potions;

/// <summary>
/// 中容武陵电池：罕见药水。烧掉手牌里的 1 张息壤，换 3 点能量。
/// 手牌里没有息壤时用不了（<see cref="PassesCustomUsabilityCheck"/>），避免白喝一瓶。
/// 走 CardCmd.Exhaust 烧牌，所以「简易镇痛药膏」这类「消耗息壤时」的遗物照常触发。
/// </summary>
public sealed class SiBatteryPotion : CustomPotionModel
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    // BaseLib 的 CustomPotionModel 默认 autoAdd=true，构造时会走 CustomContentDictionary.AddModel，
    // 而那一步要求类上带 [Pool] 特性；本作药水是列在 SiPotionPool.GenerateAllPotions() 里的，
    // 这里关掉自动注册，否则 ModelDb.Init 实例化时直接抛异常、游戏启动就退出。
    public SiBatteryPotion() : base(false)
    {
    }

    public override string? CustomPackedImagePath => "res://SiChar/art/si_potion_battery.png";
    public override string? CustomLargeImagePath => "res://SiChar/art/si_potion_battery_big.png";

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new EnergyVar(3),
    };

    /// <summary>手里没有息壤就不给喝：否则会出现「喝了什么都没发生」的白亏。</summary>
    public override bool PassesCustomUsabilityCheck
    {
        get
        {
            try
            {
                // 火堆 / 商店里没有战斗牌堆，连 CombatState 都没有，这时候别去摸 Hand。
                if (Owner?.Creature?.CombatState == null)
                {
                    return false;
                }

                return CardPile.GetCards(Owner, PileType.Hand).Any(c => c is SiXirang);
            }
            catch
            {
                return false;
            }
        }
    }

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (Owner == null)
        {
            return;
        }

        CardModel? fuel = CardPile.GetCards(Owner, PileType.Hand).FirstOrDefault(c => c is SiXirang);
        if (fuel == null)
        {
            return;
        }

        await CardCmd.Exhaust(choiceContext, fuel);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
    }
}
