using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using hoshino_armed.src.Card;

namespace hoshino_armed.src.Card.cards
{
    /// 第三只手
    /// 保留，打出任意牌时将其两张0费消耗复制品放入手牌，消耗
    public sealed class TheThirdHand : HoshinoCardModel
    {
        public override bool IsCounterCard => true;

        public override CounterTrigger Trigger => CounterTrigger.OnCardPlayed;

        protected override PileType CounterResultPile => PileType.Exhaust;

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Retain
        ];

        protected override List<DynamicVar> CanonicalVars => [
            new CardsVar(2)
        ];

        public TheThirdHand()
            : base(-1, CardType.Skill, CardRarity.Token, TargetType.Self)
        {
        }

        protected override bool ShouldTriggerOnCardPlayed(CardPlay cardPlay)
        {
            return cardPlay.Card.Owner == Owner;
        }

        protected override async Task OnCounterCardPlayed(PlayerChoiceContext cc, CardPlay cardPlay)
        {
            var clones = new List<CardModel>();
            for (int i = 0; i < base.DynamicVars.Cards.IntValue; i++)
            {
                CardModel clone = CombatState.CreateCard(cardPlay.Card, Owner);
                clone.AddKeyword(CardKeyword.Exhaust);
                clone.EnergyCost.SetThisCombat(0);
                clones.Add(clone);
            }
            await CardPileCmd.AddGeneratedCardsToCombat(clones, PileType.Hand, addedByPlayer: true);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Cards.UpgradeValueBy(1m);
        }

        public static async Task<IEnumerable<CardModel>> CreateInHand(Player owner, int count, CombatState combatState)
        {
            if (count == 0 || CombatManager.Instance.IsOverOrEnding)
                return Array.Empty<CardModel>();

            var generatedCards = new List<CardModel>();
            for (int i = 0; i < count; i++)
                generatedCards.Add(combatState.CreateCard<TheThirdHand>(owner));

            await CardPileCmd.AddGeneratedCardsToCombat(generatedCards, PileType.Hand, addedByPlayer: true);
            return generatedCards;
        }

        public static async Task<CardModel?> CreateInHand(Player owner, CombatState combatState)
        {
            return (await CreateInHand(owner, 1, combatState)).FirstOrDefault();
        }
    }
}
