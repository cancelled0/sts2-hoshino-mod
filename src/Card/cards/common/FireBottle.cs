 using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace hoshino_armed.src.Card.cards.common
{
    //燃烧瓶
    //2c，给予所有敌人5点灼烧
    public sealed class FireBottle : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new PowerVar<BurnedPower>(5m)
            ];
        public FireBottle() :
            base(2, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            await PowerCmd.Apply<BurnedPower>(cardPlay.Target, base.DynamicVars["BurnedPower"].BaseValue, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars["BurnedPower"].UpgradeValueBy(1m); 
        }
    }
}
