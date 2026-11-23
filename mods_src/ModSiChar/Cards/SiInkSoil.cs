#nullable enable
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace SiChar.Cards;

/// <summary>
/// 墨壤：墨水满 5 点结算时生成在手里的燃料衍生牌。
/// 三个关键点：
///   · 不保留  -> 本回合没花掉就照常弃置（对手牌位有代价）
///   · 不消耗  -> 打出后进弃牌堆，不是消耗堆：不触发 AfterCardExhausted，不喂禁区/回锋/怒潮
///   · 抽 1    -> 它自己换一张牌，所以塞进牌堆也不吃摸牌节奏
/// 被焚灶/枢转/伏龙/封印/画中争锋当燃料付掉时走 CardCmd.Exhaust，
/// 那条路径是「被消耗」，会正常计入消耗计数（SiFuel.IsFuel 统一判定）。
/// </summary>
public sealed class SiInkSoil : SiCardModel
{
    /// <summary>衍生牌不参与升级。</summary>
    public override int MaxUpgradeLevel => 0;

    public SiInkSoil() : base(0, CardType.Skill, CardRarity.Token, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, 1, Owner);
    }

    /// <summary>生成一张墨壤并加入手牌。与息壤同一条路径，手牌上限与加牌特效一致。</summary>
    public static async Task CreateInHand(Player owner)
    {
        ICombatState combat = owner.Creature?.CombatState;
        if (combat == null)
        {
            return;
        }

        SiInkSoil card = combat.CreateCard<SiInkSoil>(owner);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, owner);
    }
}
