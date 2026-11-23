using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Cards;

/// <summary>
/// 净水节点：1 费罕见技能，把抽牌堆里的 2 张牌变成息壤，自身消耗。
/// 升级：去掉「消耗」（RemoveKeyword，原版 Chill / DemonicShield 同款），费用不变。
/// 转换用 CardCmd.TransformTo&lt;SiXirang&gt;（原版 Charge 的写法），
/// 目标卡直接生成同堆同位置，不需要先手写 CombatState.CreateCard。
/// 只过滤不可转换的牌（Eternal 等）；已经是息壤的牌也允许选中 ——
/// 玩家有时就是想把牌堆里的息壤重铸一遍（换实例、清掉附魔/减费之类），
/// 所以不要再把 SiXirang 排除在外，是否白吃一次转换交给玩家自己判断。
/// </summary>
public sealed class SiCleanseNode : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(2),
    };

    public override HashSet<CardKeyword> CanonicalKeywords => new HashSet<CardKeyword>
    {
        CardKeyword.Exhaust,
    };

    /// <summary>对标原版污秽攻击的“黏液”缩略图：悬停时直接看到息壤本体。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        HoverTipFactory.FromCard(ModelDb.Card<SiXirang>()),
    };


    public SiCleanseNode()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        List<CardModel> selection = (await CardSelectCmd.FromCombatPile(
            choiceContext,
            PileType.Draw.GetPile(Owner),
            Owner,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, DynamicVars.Cards.IntValue),
            c => c != null && c.IsTransformable)).ToList();

        foreach (CardModel item in selection)
        {
            await CardCmd.TransformTo<SiXirang>(item);
        }
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
