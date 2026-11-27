using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using SiChar.Relics;

namespace SiChar.Pools;

public sealed class SiRelicPool : CustomRelicPoolModel
{
    // 不要覆盖 EnergyColorName：基类返回 CustomEnergyIconPatches.GetEnergyColorName(Id)
    //（形如 POOL∴SICHAR-SI_...），那个 ∴ 是自定义能量图标补丁的触发条件；写成纯 "si" 会回退到不存在的 ui_atlas 贴图。
    public override bool IsShared => false;

    // 遗物描述里若用到能量图标，同样按 relic.Pool 取颜色名，这里补上自定义图标路径。
    public override string? BigEnergyIconPath => "res://SiChar/art/si_energy_icon.png";
    public override string? TextEnergyIconPath => "res://images/packed/sprite_fonts/si_energy_icon.png";
    // 只列自有内容即可：RelicGrabBag.Populate(Player, Rng)（game_decomp/src/Core/Runs/RelicGrabBag.cs）
    // 会先并入 ModelDb.RelicPool<SharedRelicPool>() 的 118 件通用遗物，再拼角色自己的池。

    protected override IEnumerable<RelicModel> GenerateAllRelics() => new List<RelicModel>
    {
        ModelDb.Relic<SiShuRang>(),
        // 扩容Ⅱ型只在欧罗巴斯之触里出现；Starter 稀有度被 RelicGrabBag._rarities 过滤，不会掉成普通遗物。
        ModelDb.Relic<SiShuRangMk2>(),
        ModelDb.Relic<SiPainOintment>(),
        ModelDb.Relic<SiDragonBubble>(),
        ModelDb.Relic<SiLuckyScratch>(),
        ModelDb.Relic<SiYuanYuanPuzzle>()
    };
}
