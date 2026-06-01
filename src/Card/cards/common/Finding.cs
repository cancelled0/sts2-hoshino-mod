using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.common
{
    //翻找
    //1c技能，获得4点格挡，从弃牌堆选择一张反击牌放入你的手牌，弃一张牌
    public sealed class Finding : HoshinoCardModel
    {
        public override bool GainsBlock => true;

        protected override List<DynamicVar> CanonicalVars => [
            new BlockVar(4m, ValueProp.Move)
        ];

        public Finding() :
            base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

            // 从弃牌堆选择一张反击牌放入手牌
            var counterCards = PileType.Discard.GetPile(Owner).Cards
                .OfType<HoshinoCardModel>()
                .Where(c => c.IsCounterCard)
                .ToList();

            if (counterCards.Count > 0)
            {
                var prefs = new CardSelectorPrefs(base.SelectionScreenPrompt, 1);
                var selected = (await CardSelectCmd.FromSimpleGrid(
                    choiceContext, counterCards, base.Owner, prefs)).FirstOrDefault();

                if (selected != null)
                    await CardPileCmd.Add(selected, PileType.Hand);
            }

            // 弃一张牌
            var handCards = PileType.Hand.GetPile(Owner).Cards.ToList();
            if (handCards.Count > 0)
            {
                var discardPrefs = new CardSelectorPrefs(base.SelectionScreenPrompt, 1);
                var toDiscard = (await CardSelectCmd.FromSimpleGrid(
                    choiceContext, handCards, base.Owner, discardPrefs)).FirstOrDefault();

                if (toDiscard != null)
                    await CardCmd.Discard(choiceContext, toDiscard);
            }
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Block.UpgradeValueBy(2m);
        }
    }
}
