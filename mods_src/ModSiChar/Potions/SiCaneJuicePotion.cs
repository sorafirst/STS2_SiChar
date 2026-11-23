using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Potions;

/// <summary>
/// 瓶装脆蔗汁：普通药水。随机挑一个场上化物加 3 层，走化物自身的 WithBonus（阶位/加速红利照算）。
/// 场上一个化物都没有时无事发生 —— 药水照样消耗，和画中争锋的判定一致。
/// </summary>
public sealed class SiCaneJuicePotion : CustomPotionModel
{
    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    // BaseLib 的 CustomPotionModel 默认 autoAdd=true，构造时会走 CustomContentDictionary.AddModel，
    // 而那一步要求类上带 [Pool] 特性；本作药水是列在 SiPotionPool.GenerateAllPotions() 里的，
    // 这里关掉自动注册，否则 ModelDb.Init 实例化时直接抛异常、游戏启动就退出。
    public SiCaneJuicePotion() : base(false)
    {
    }

    public override string? CustomPackedImagePath => "res://SiChar/art/si_potion_cane_juice.png";
    public override string? CustomLargeImagePath => "res://SiChar/art/si_potion_cane_juice_big.png";

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 3m),
    };

    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        List<SiMinionPower> pool = SiMinionRegistry.All(Owner);
        if (pool.Count == 0 || Owner?.RunState == null)
        {
            return Task.CompletedTask;
        }

        SiMinionPower? picked = Owner.RunState.Rng.CombatTargets.NextItem(pool);
        picked?.AddStacks(picked.WithBonus(DynamicVars["Stacks"].IntValue));
        return Task.CompletedTask;
    }
}
