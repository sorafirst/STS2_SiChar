using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Cards;
using SiChar.Cards;

namespace SiChar.Potions;

/// <summary>
/// 清炖息壤球：普通药水。把 2 张息壤直接塞进手牌。
/// 息壤是「保留 + 消耗」的 0 费燃料，所以这瓶是纯粹的应急燃料 —— 和薪尽的分工是「不要手牌」。
/// </summary>
public sealed class SiXirangSoupPotion : CustomPotionModel
{
    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    // BaseLib 的 CustomPotionModel 默认 autoAdd=true，构造时会走 CustomContentDictionary.AddModel，
    // 而那一步要求类上带 [Pool] 特性；本作药水是列在 SiPotionPool.GenerateAllPotions() 里的，
    // 这里关掉自动注册，否则 ModelDb.Init 实例化时直接抛异常、游戏启动就退出。
    public SiXirangSoupPotion() : base(false)
    {
    }

    public override string? CustomPackedImagePath => "res://SiChar/art/si_potion_xirang_soup.png";
    public override string? CustomLargeImagePath => "res://SiChar/art/si_potion_xirang_soup_big.png";

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(2),
    };

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        int count = DynamicVars.Cards.IntValue;
        for (int i = 0; i < count; i++)
        {
            await SiXirang.CreateInHand(Owner);
        }
    }
}
