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
/// 浓墨：1 费 / 罕见 / 能力 / 自身。
/// 每回合你第一次打出施加墨痕的牌时，该牌对每名目标额外施加 1 层。
/// 「按牌算不按目标算」的判定在 SiDenseInkPower 里，施加一律走 SiInk.Apply。
/// 升级：固有（第一回合就能铺开，是墨痕流开局的关键一手）。
/// </summary>
public sealed class SiDenseInk : SiCardModel
{
    public SiDenseInk() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DynamicVar("InkBonus", 1m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiDenseInkPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);   // 2 → 1 费
}
