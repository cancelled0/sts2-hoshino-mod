using hoshino_armed.src.Card;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using System.Collections.Generic;

namespace hoshino_armed.src.Card.cards.uncommon
{
    // 嘲讽
    // 1c能力，敌方在他自己的回合受到的伤害+2
    public sealed class Mocking : HoshinoCardModel
    {

        protected override List<DynamicVar> CanonicalVars => [
            new PowerVar<MockingPower>(2m)
            ];

        public Mocking() :
            base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await PowerCmd.Apply<MockingPower>(cardPlay.Target, base.DynamicVars["MockingPower"].BaseValue, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars["MockingPower"].UpgradeValueBy(1m);//受到的伤害+3
        }
    }
}
