using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 献祭：1 费 / 罕见 / 攻击 / 全体。
/// 化物改版占位：这张牌依赖旧的「单个化物」体系（层数/存在），新版统一改成「写意 10」。
/// </summary>
public sealed class SiOffering : SiCardModel
{
    private const int WriteIntentAmount = 10;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("WriteIntent", WriteIntentAmount),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    public SiOffering() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await SiWriteIntent.Add(choiceContext, Owner, DynamicVars["WriteIntent"].IntValue, this);
    }
}
