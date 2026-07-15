using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace hoshino_armed.src.Card.cards.rare
{
    //恐怖化
    //2c，能力，获得一层HorriblePower
    public sealed class Horrible : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new PowerVar<HorriblePower>(1m),
            new PowerVar<WeakPointPower>(1m)
        ];

        public Horrible()
            : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await PowerCmd.Apply<HorriblePower>(cardPlay.Target, base.DynamicVars["HorriblePower"].BaseValue, base.Owner.Creature, this);

            if (IsUpgraded)
            {
                foreach (Creature enemy in base.CombatState.Enemies)
                {
                    await PowerCmd.Apply<WeakPointPower>(enemy, base.DynamicVars["WeakPointPower"].BaseValue, base.Owner.Creature, this);
                }   
            }
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars["HorriblePower"].UpgradeValueBy(1m);
        }
    }
}

