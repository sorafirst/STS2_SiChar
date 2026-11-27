#nullable enable
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 墨染：1 费 / 罕见 / 能力 / 自身。
/// 每个我方回合开始时，给所有敌人各施加 1（升级 2）层墨痕。
///
/// 与 浓墨 不同：浓墨放大「你打出的施加牌」，墨染是「不给牌也能自己铺」，
/// 两张叠在一起时，每回合第一张施加牌吃一次浓墨、回合开头再白吃一轮墨染。
/// 多张墨染直接叠层数（Counter 叠 Stack），第二张开始每回合 2 层。
/// </summary>
public sealed class SiInkDye : SiCardModel
{
    public SiInkDye() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("InkPerTurn", 1m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiInkDyePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["InkPerTurn"].IntValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade() => DynamicVars["InkPerTurn"].UpgradeValueBy(1m);
}
