using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 过载：1 费 / 罕见 / 技能 / 自身。
/// 将 2（3）张息壤加入手牌，但本回合所有需要消耗息壤的牌，消耗量 +1。
/// 这是一张「先透支后结算」的牌：净产出 2 张燃料、但每张燃料牌要多烧 1 张，
/// 所以只有当回合能连着打出两张以上燃料牌时才划算 —— 与怒潮/禁区抢时间。
/// 加价由 SiOverloadPower 承载，SiFuel.Required 统一读取。
/// </summary>
public sealed class SiOverload : SiCardModel
{
    public SiOverload() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(2),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromCard(ModelDb.Card<SiXirang>()) };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int count = DynamicVars.Cards.IntValue;
        for (int i = 0; i < count; i++)
        {
            await SiXirang.CreateInHand(Owner);
        }

        await PowerCmd.Apply<SiOverloadPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}
