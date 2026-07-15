using System.Collections.Generic;
using System.Threading.Tasks;
using hoshino_armed.src.Card;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.basic
{
    public sealed class DefendHoshino : HoshinoCardModel
    {
        public override bool GainsBlock => true;

        protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Defend };

        //获得5点格挡
        protected override List<DynamicVar> CanonicalVars => [new BlockVar(5m, ValueProp.Move)];

        public DefendHoshino() :
            base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Block.UpgradeValueBy(3m);
        }


    }
}