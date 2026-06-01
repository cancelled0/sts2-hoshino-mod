using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.basic
{
    //反应装甲
    //1c，获得4点格挡，直到你的下个回合开始，你每打出一张反击牌，获得3点格挡
    public sealed class ReactiveArmour : HoshinoCardModel
    {
        public override bool GainsBlock => true;

        protected override List<DynamicVar> CanonicalVars => [
            new PowerVar<ReactiveArmourPower>(3m),
            new BlockVar(4m, ValueProp.Move)
            ];

        public ReactiveArmour() :
            base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            await CreatureCmd.GainBlock(cardPlay.Target, base.DynamicVars.Block, cardPlay);
            await PowerCmd.Apply<ReactiveArmourPower>(cardPlay.Target, base.DynamicVars["ReactiveArmourPower"].BaseValue, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars["ReactiveArmourPower"].UpgradeValueBy(1m);
        }
    }
}
