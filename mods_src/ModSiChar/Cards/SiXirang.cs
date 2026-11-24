using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace SiChar.Cards;

/// <summary>
/// 息壤：封印的燃料，也是洪炉/遗物产出的衍生牌。
/// 三个关键点都靠原版机制表达，没有自定义资源：
///   Retain  -> 回合结束不弃置（CardKeyword.Retain）
///   Exhaust -> 打出后进消耗堆（CardKeyword.Exhaust）
///   Token   -> 不进任何卡池，只能被生成
/// 被封印当作材料消耗时走 CardCmd.Exhaust，等同于"被消耗"，不是"打出"，
/// 所以不会触发这里的抽牌/弃牌。
/// </summary>
public sealed class SiXirang : SiCardModel
{
    /// <summary>衍生牌不参与升级：MaxUpgradeLevel = 0 时引擎的 IsUpgradable 直接为 false。</summary>
    public override int MaxUpgradeLevel => 0;

    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword>
    {
        CardKeyword.Retain,
        CardKeyword.Exhaust,
    };

    public SiXirang() : base(0, CardType.Skill, CardRarity.Token, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 平衡改动：取消「然后弃 1 张牌」—— 0 费抽 2 弃 1 配合枢转的过牌，
        // 让燃料流的每张牌都在净赚手牌。现在只保留固定抽 2。
        await CardPileCmd.Draw(choiceContext, 2, Owner);
    }

    /// <summary>
    /// 生成一张新的息壤并加入手牌。洪炉与起始遗物共用这一条路径，
    /// 保证"生成"行为（计入手牌上限、触发加牌特效）和原版一致。
    /// </summary>
    public static async Task CreateInHand(Player owner)
    {
        ICombatState combat = owner.Creature?.CombatState;
        if (combat == null)
        {
            return;
        }

        SiXirang card = combat.CreateCard<SiXirang>(owner);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, owner);
    }

    /// <summary>
    /// 生成一张新的息壤并洗入抽牌堆（随机位置，不是牌堆顶）。
    /// 灌壤走这条：产出的燃料当回合摸不到，要等下一次洗牌或抽牌节奏，
    /// 但也不会因为手牌满而溢出 —— 产能进的是循环，不是手牌。
    /// </summary>
    public static async Task CreateInDrawPile(Player owner)
    {
        ICombatState combat = owner.Creature?.CombatState;
        if (combat == null)
        {
            return;
        }

        SiXirang card = combat.CreateCard<SiXirang>(owner);
        var result = await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, owner, CardPilePosition.Random);

        // 和原版塞牌一致：先在手牌区上方亮出这张牌，再落进抽牌堆。
        // PreviewCardPileAdd 自带 LocalContext.IsMine 判断，多人时只有自己看得见。
        CardCmd.PreviewCardPileAdd(result, 1.2f);
        await Cmd.Wait(1f);
    }
}
