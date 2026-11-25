using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 合作：1 费 / 稀有 / 技能 / 消耗（升级去掉消耗）。
/// 选手牌中的化物牌融合成一张：主卡牌的写意缩放保留，其余卡牌的初始效果全部叠加。
/// </summary>
public sealed class SiCoop : SiCardModel
{
    public SiCoop() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiChar.Keywords.SiKeywords.CoopFuse, CardKeyword.Exhaust };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    protected override bool IsPlayable =>
        Owner == null || PileType.Hand.GetPile(Owner).Cards.Count(SiCreaUtil.IsCrea) >= 2;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> creas = PileType.Hand.GetPile(Owner).Cards.Where(SiCreaUtil.IsCrea).ToList();
        if (creas.Count < 2)
        {
            return;
        }

        List<CardModel> picked;
        CardModel main;

        bool allSame = creas.Select(c => c.GetType()).Distinct().Count() == 1;
        if (allSame)
        {
            // 全是同名：直接选要融的卡，不分主次。
            picked = (await CardSelectCmd.FromHand(
                choiceContext, Owner,
                new CardSelectorPrefs(new LocString("cards", "SICHAR-SI_COOP_PICK_PROMPT"), 2, Math.Min(3, creas.Count)),
                SiCreaUtil.IsCrea, this)).ToList();
            if (picked.Count < 2)
            {
                return;
            }

            main = picked[0];
        }
        else
        {
            main = (await CardSelectCmd.FromHand(
                choiceContext, Owner,
                new CardSelectorPrefs(new LocString("cards", "SICHAR-SI_COOP_MAIN_PROMPT"), 1),
                SiCreaUtil.IsCrea, this)).FirstOrDefault() ?? creas[0];

            List<CardModel> others = creas.Where(c => c != main).ToList();
            picked = new List<CardModel> { main };
            picked.AddRange(await CardSelectCmd.FromHand(
                choiceContext, Owner,
                new CardSelectorPrefs(new LocString("cards", "SICHAR-SI_COOP_ADD_PROMPT"), 1, Math.Min(2, others.Count)),   // 主卡 + 至多 2 张叠加 = 3 张
                card => card != main && SiCreaUtil.IsCrea(card), this));
        }

        int draw = 0, block = 0, damage = 0, energy = 0;
        string primary = KindOf(main);

        foreach (CardModel card in picked)
        {
            read(card);
        }

        void read(CardModel card)
        {
            switch (card)
            {
                case SiCadence: draw += 3; break;
                case SiFortune: block += 10; break;
                case SiQuench: energy += 2; break;
                case SiStratagem: damage += 12; break;
            }
        }

        foreach (CardModel card in picked)
        {
            await CardCmd.Exhaust(choiceContext, card);
        }

        ICombatState? combat = Owner.Creature.CombatState;
        if (combat == null)
        {
            return;
        }

        // 融合里只要有用奇（不管主卡还是叠加），结果就是攻击牌。
        bool hasYongqi = picked.Any(card => card is SiStratagem);

        SiFusedBase fused = (primary, hasYongqi) switch
        {
            ("cadence", false) => combat.CreateCard<SiCadenceFused>(Owner),
            ("fortune", false) => combat.CreateCard<SiFortuneFused>(Owner),
            ("quench", false) => combat.CreateCard<SiQuenchFused>(Owner),
            (_, false) => combat.CreateCard<SiStratagemFused>(Owner),
            ("cadence", true) => combat.CreateCard<SiCadenceFusedAttack>(Owner),
            ("fortune", true) => combat.CreateCard<SiFortuneFusedAttack>(Owner),
            ("quench", true) => combat.CreateCard<SiQuenchFusedAttack>(Owner),
            _ => combat.CreateCard<SiStratagemFusedAttack>(Owner),
        };
        fused.PrimaryKind = primary;
        fused.BaseReplayCount = main.BaseReplayCount;   // 重放这类附加词条跟着主卡牌走
        fused.Draw = draw;
        fused.Block = block;
        fused.Damage = damage;
        fused.Energy = energy;
        await CardPileCmd.AddGeneratedCardToCombat(fused, PileType.Hand, Owner);
    }

    private static string KindOf(CardModel card)
    {
        return card switch
        {
            SiCadence => "cadence",
            SiFortune => "fortune",
            SiQuench => "quench",
            SiStratagem => "stratagem",
            _ => "",
        };
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}
