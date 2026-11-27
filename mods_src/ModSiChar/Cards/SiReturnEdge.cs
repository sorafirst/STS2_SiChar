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
/// 回锋：1 费 / 稀有 / 能力 / 自身。
/// 每次消耗息壤，随机给予一名敌人 1（2）层墨痕。
/// 判定挂在能力的 AfterCardExhausted 上（与怒潮同一条通道），
/// 息壤无论是当燃料烧掉、被枢转烧掉还是被自己打出后消耗，都算一次。
/// </summary>
public sealed class SiReturnEdge : SiCardModel
{
    public SiReturnEdge() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new PowerVar<SiInkMarkPower>("InkMark", 1m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiReturnEdgePower>(
            choiceContext, Owner.Creature, DynamicVars["InkMark"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["InkMark"].UpgradeValueBy(1m);
}
