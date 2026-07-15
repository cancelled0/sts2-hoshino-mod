using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands.Builders;
using hoshino_armed.src.Card;
using hoshino_armed.src.Power;


namespace hoshino_armed.src.Card.cards.common
{
    //闪光弹
    //1c，给予所有敌人2层弱点标记，消耗
    public sealed class FlashBang : HoshinoCardModel {

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Exhaust
            ];

        protected override List<DynamicVar> CanonicalVars => [
            new PowerVar<WeakPointPower>(2m)
        ];

        public FlashBang():
            base(1, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
            { 
            }

        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            await PowerCmd.Apply<WeakPointPower>(cardPlay.Target, base.DynamicVars["WeakPointPower"].BaseValue, base.Owner.Creature, this);
            await PowerCmd.Apply<VulnerablePower>(cardPlay.Target, 1m, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars["WeakPointPower"].UpgradeValueBy(1m);
            AddKeyword(CardKeyword.Retain);
        }
    
    }

}
