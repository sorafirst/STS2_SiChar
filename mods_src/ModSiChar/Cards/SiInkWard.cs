#nullable enable
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 墨守：1 费 / 罕见 / 能力 / 自身。
/// 每触发 1 层墨痕，获得 4（6）点格挡。
/// 触发点在 SiInkMarkPower 里「确实吃到加成并扣层」的两处（本体一次 + 回锋追加一次），
/// 也就是回锋能直接让这张牌一回合多吃一次格挡。
/// 格挡用 ValueProp.Unpowered：不吃敏捷，只跟本能力的层数走。
/// </summary>
public sealed class SiInkWard : SiCardModel
{
    public SiInkWard() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new BlockVar(4m, ValueProp.Unpowered)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiInkWardPower>(
            choiceContext, Owner.Creature, DynamicVars.Block.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2m);
}
