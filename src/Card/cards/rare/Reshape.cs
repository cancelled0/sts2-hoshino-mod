using hoshino_armed.src.Card;
using hoshino_armed.src.Card.cards;
using MegaCrit.Sts2.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.rare
{
    //重塑现实
    //2c技能，虚无，将一张第三只手放入你的手牌

    public sealed class Reshape : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new CardsVar(1)
            ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Ethereal
            ];

        public Reshape():
            base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            await TheThirdHand.CreateInHand(Owner, base.DynamicVars.Cards.IntValue, CombatState);
        } 

        protected override void OnUpgrade()
        {
            RemoveKeyword(CardKeyword.Ethereal);//去除虚无
        }
    }
}
