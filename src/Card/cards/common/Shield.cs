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
    public sealed class Shield : CardModel
    {

        //举盾
        //2c技能，保留，获得16点格挡

        public override bool GainsBlock => true;

        protected override List<DynamicVar> CanonicalVars => [
            new BlockVar(16m,ValueProp.Move)
            ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Retain
            ];

        public Shield() :
            base(2, CardType.Skill, CardRarity.Common, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Block.UpgradeValueBy(4m);//+4格挡
        }
    }
}
