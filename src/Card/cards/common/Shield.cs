using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace hoshino_armed.src.Card.cards.common
{
    public sealed class Shield : HoshinoCardModel
    {

        //举盾
        //2c技能，获得12点格挡，进入防御姿态

        public override bool GainsBlock => true;

        protected override List<DynamicVar> CanonicalVars => [
            new BlockVar(12m, ValueProp.Move)
            ];

        public Shield() :
            base(2, CardType.Skill, CardRarity.Common, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
            await PowerCmd.Remove<AttackFormPower>(Owner.Creature);
            await PowerCmd.Apply<DefenseFormPower>(Owner.Creature, 1m, Owner.Creature, this);
        }
         
        protected override void OnUpgrade()
        {
            DynamicVars.Block.UpgradeValueBy(4m);//+4格挡
        }
    }
}
