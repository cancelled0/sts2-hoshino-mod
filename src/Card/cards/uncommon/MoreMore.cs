using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace hoshino_armed.src.Card.cards.uncommon
{
    //再来，再来
    //2c能力，当你失去生命时，回复1点生命
    public sealed class MoreMore: HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new PowerVar<MoreMorePower>(1m)
            ];
     
        public MoreMore():
           base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
            {
            }
        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            //获得对应的能力
            await PowerCmd.Apply<MoreMorePower>(
                Owner.Creature,
                base.DynamicVars["MoreMorePower"].BaseValue,
                Owner.Creature,
                this);
        }

        protected override void OnUpgrade()
        {
            base.EnergyCost.UpgradeBy(-1);//减1c
        }

    }
}
