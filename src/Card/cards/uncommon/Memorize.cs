using hoshino_armed.src.Card;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.uncommon
{
    // 追忆
    // 1c，选择消耗牌堆的两张牌放入手牌，将两张眩晕放入你的弃牌堆，消耗
    public sealed class Memorize : HoshinoCardModel
    {

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Exhaust
            ];

        protected override List<DynamicVar> CanonicalVars => [
            new CardsVar(2)
        ];

        public Memorize()
            : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            CardPile exhaustPile = PileType.Exhaust.GetPile(base.Owner);
            if (exhaustPile.Cards.Count > 0)
            {
                int selectCount = Math.Min(base.DynamicVars.Cards.IntValue, exhaustPile.Cards.Count);
                IEnumerable<CardModel> selectedCards = await CardSelectCmd.FromSimpleGrid(
                    choiceContext,
                    exhaustPile.Cards,
                    base.Owner,
                    new CardSelectorPrefs(base.SelectionScreenPrompt, selectCount));
                if (selectedCards.Any())
                {
                    await CardPileCmd.Add(selectedCards, PileType.Hand);
                }
            }

            for (int i = 0; i < base.DynamicVars.Cards.IntValue; i++)
            {
                CardModel dazed = base.CombatState.CreateCard<Dazed>(base.Owner);
                CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(dazed, PileType.Discard, addedByPlayer: true));
            }
            await Cmd.Wait(0.5f);
        }

        protected override void OnUpgrade()
        {
            base.EnergyCost.UpgradeBy(-1);
        }
    }
}
