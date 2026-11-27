using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Potions;

/// <summary>
/// 蓄石秘剂：罕见药水。给目标挂上「蓄石」两回合，每个回合开始时给它 8 层活力。
/// 活力只对「自己打出的攻击」生效，所以这瓶一般是给自己（或队友）灌。
/// </summary>
public sealed class SiStoneElixirPotion : CustomPotionModel
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    // 药水的 AnyAlly 判定是「同阵营但不是自己」（PotionModel.IsValidTarget：target != Owner.Creature），
    // 单人局里永远没有合法目标 -> 整瓶用不了。AnyPlayer 才是原版药水的拖拽目标口径（54 瓶都用它）：
    // 拖给自己就能生效，联机时也能拖给队友。
    public override TargetType TargetType => TargetType.AnyPlayer;

    // BaseLib 的 CustomPotionModel 默认 autoAdd=true，构造时会走 CustomContentDictionary.AddModel，
    // 而那一步要求类上带 [Pool] 特性；本作药水是列在 SiPotionPool.GenerateAllPotions() 里的，
    // 这里关掉自动注册，否则 ModelDb.Init 实例化时直接抛异常、游戏启动就退出。
    public SiStoneElixirPotion() : base(false)
    {
    }

    public override string? CustomPackedImagePath => "res://SiChar/art/si_potion_stone_elixir.png";
    public override string? CustomLargeImagePath => "res://SiChar/art/si_potion_stone_elixir_big.png";

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Turns", 2m),
        new IntVar("Vigor", 8m),
    };

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        AssertValidForTargetedPotion(target);
        await PowerCmd.Apply<SiStoneElixirPower>(choiceContext, target, DynamicVars["Turns"].IntValue, Owner.Creature, null);
    }
}
