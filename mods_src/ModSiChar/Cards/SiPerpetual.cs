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
/// 永续：远古能力牌，1 费。挂上后每打出 1 张牌，就对随机一名敌人施加 1 层墨痕；
/// 升级获得固有（Innate），开局第一回合必在手。
/// 判定走 AbstractModel.AfterCardPlayed 广播，任何来源的牌（含衍生牌、克隆）都算一次。
/// </summary>
public sealed class SiPerpetual : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new PowerVar<SiPerpetualPower>("Perpetual", 1m),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        HoverTipFactory.FromPower<SiInkMarkPower>(),
    };

    public SiPerpetual() : base(1, CardType.Power, CardRarity.Ancient, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiPerpetualPower>(choiceContext, Owner.Creature, DynamicVars["Perpetual"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
