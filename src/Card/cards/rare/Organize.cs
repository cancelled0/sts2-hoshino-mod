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

namespace hoshino_armed.src.Card.cards.rare
{
    //战前准备
    //1c，固有，选择你抽牌堆的两张牌加入你的手牌，消耗
    public sealed class Organize : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new CardsVar(2)
        ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Innate,
            CardKeyword.Exhaust
        ];

        public Organize():
            base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            CardPile pile = PileType.Draw.GetPile(base.Owner);
            if (pile.Cards.Count == 0)
            {
                return;
            }
            int count = Math.Min(base.DynamicVars.Cards.IntValue, 10 - PileType.Hand.GetPile(base.Owner).Cards.Count);
            if (count <= 0)
            {
                return;
            }
            await CardPileCmd.Add(await CardSelectCmd.FromSimpleGrid(choiceContext, pile.Cards, base.Owner, new CardSelectorPrefs(base.SelectionScreenPrompt, count)), PileType.Hand);
        }

        protected override void OnUpgrade()
        {
            base.EnergyCost.UpgradeBy(-1);
        }
    }
}