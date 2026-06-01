using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using hoshino_armed.src.Power;

namespace hoshino_armed.src.Card.cards.rare
{
    //恐怖化
    //2c，能力，获得一层HorriblePower
    public sealed class Horrible : HoshinoCardModel
    {
        public Horrible()
            : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await PowerCmd.Apply<HorriblePower>(cardPlay.Target, 1m, base.Owner.Creature, this);

            if (IsUpgraded)
            {
                foreach (Creature enemy in base.CombatState.Enemies)
                {
                    await PowerCmd.Apply<WeakPointPower>(enemy, 1m, base.Owner.Creature, this);
                }   
            }
        }

        protected override void OnUpgrade()
        {
            //给予所有敌人一层弱点标记
        }
    }
}

