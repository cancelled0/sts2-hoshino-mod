using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using hoshino_armed.src.Power;

namespace hoshino_armed.src.Card.cards.uncommon
{
    //后发制人
    //1c能力，当你打出一张反击牌时，直到你的回合结束，获得2点力量
    public sealed class AfterActs : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new PowerVar<AfterActPower>(2m)
        ];

        public AfterActs():
            base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await PowerCmd.Apply<AfterActPower>(cardPlay.Target, base.DynamicVars["AfterActPower"].BaseValue, base.Owner.Creature, this);
        }
        protected override void OnUpgrade()
        {
            AddKeyword(CardKeyword.Innate);//升级后固有
        }
    }
}
