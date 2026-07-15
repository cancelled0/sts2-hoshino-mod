using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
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
    //灼烧止血
    //1c技能，回复12点生命，获得3层灼烧，消耗
    public sealed class Hemostatic : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new HealVar(12m),
            new PowerVar<BurnedPower>(3m)
            ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Exhaust
            ];

        public Hemostatic():
            base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) 
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.Heal(cardPlay.Target, base.DynamicVars.Heal.BaseValue);
            await PowerCmd.Apply<BurnedPower>(cardPlay.Target, base.DynamicVars["BurnedPower"].BaseValue, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Heal.UpgradeValueBy(2m);//回复15点生命
            base.DynamicVars["BurnedPower"].UpgradeValueBy(1m);
        }
    }
}
