using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace SiChar.Potions;

/// <summary>
/// 游人酒：普通药水。从抽牌堆里随机打出 2 张牌（抽牌堆空会先洗牌）。
/// 走引擎的 AutoPlayFromDrawPile + CardPilePosition.Random，和原版「魔鬼之液」同一套流程，
/// 目标选择、费用、打出动画全由引擎负责，不消耗能量。
/// </summary>
public sealed class SiWandererWinePotion : CustomPotionModel
{
    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    // BaseLib 的 CustomPotionModel 默认 autoAdd=true，构造时会走 CustomContentDictionary.AddModel，
    // 而那一步要求类上带 [Pool] 特性；本作药水是列在 SiPotionPool.GenerateAllPotions() 里的，
    // 这里关掉自动注册，否则 ModelDb.Init 实例化时直接抛异常、游戏启动就退出。
    public SiWandererWinePotion() : base(false)
    {
    }

    public override string? CustomPackedImagePath => "res://SiChar/art/si_potion_wanderer_wine.png";
    public override string? CustomLargeImagePath => "res://SiChar/art/si_potion_wanderer_wine_big.png";

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        await CardPileCmd.AutoPlayFromDrawPile(choiceContext, Owner, 2, CardPilePosition.Random, false);
    }
}
