using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using SiChar.Potions;

namespace SiChar.Pools;

public sealed class SiPotionPool : CustomPotionPoolModel
{
    // 不要覆盖 EnergyColorName：基类返回 CustomEnergyIconPatches.GetEnergyColorName(Id)，带 ∴ 才会走自定义图标。
    public override bool IsShared => false;

    // 药水的 {Energy:energyIcons()} 走 EnergyIconHelper.GetPrefix(potion) -> potion.Pool.EnergyColorName，
    // 也就是这个池。缺了这两个路径，BaseLib 的自定义图标补丁会放行，游戏去读
    // ui_atlas.sprites/card/energy_pool∴sichar-si_potion_pool.tres（不存在）-> 图标空白。
    public override string? BigEnergyIconPath => "res://SiChar/art/si_energy_icon.png";
    public override string? TextEnergyIconPath => "res://images/packed/sprite_fonts/si_energy_icon.png";
    // 角色药水池会和 ModelDb.PotionPool<SharedPotionPool>() 拼起来（PotionFactory.cs:94），这里只列祀自己的。
    protected override IEnumerable<PotionModel> GenerateAllPotions() => new List<PotionModel>
    {
        ModelDb.Potion<SiXirangSoupPotion>(),
        ModelDb.Potion<SiWandererWinePotion>(),
        ModelDb.Potion<SiCaneJuicePotion>(),
        ModelDb.Potion<SiStoneElixirPotion>(),
        ModelDb.Potion<SiBatteryPotion>(),
    };
}
