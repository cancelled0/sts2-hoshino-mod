using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands.Builders;

namespace hoshino_armed.src.Card.cards.common
{
    public sealed class Squat : HoshinoCardModel
    {
        //抱头蹲防
        //0c，保留，抽一张牌，反击：受到伤害时，获得6点格挡，抽两张牌

        public override bool IsCounterCard => true;

        public override bool GainsBlock => true;

        protected override List<DynamicVar> CanonicalVars => [
            new BlockVar(6m, ValueProp.Move)
            ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Retain
            ];

        public Squat():
            base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
        {
        }

        protected override async Task OnCounterDamaged(PlayerChoiceContext cc, Creature dealer)
        {
            await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, null);
            await CardPileCmd.Draw(cc, 2m, base.Owner);
        }

        protected override async Task OnPlay(PlayerChoiceContext cc, CardPlay cardPlay)
        {
            await CardPileCmd.Draw(cc, 1m, base.Owner);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Block.UpgradeValueBy(2m);//获得8点格挡
        }
    }
}
