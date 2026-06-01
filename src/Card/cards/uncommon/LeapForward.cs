using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace hoshino_armed.src.Card.cards.uncommon
{
    //跃进
    //0c，保留，抽一张牌，反击：受到伤害时，抽4张牌
    public sealed class LeapForward : HoshinoCardModel
    {
        public override bool IsCounterCard => true;

        protected override List<DynamicVar> CanonicalVars => [
            new CardsVar(4)
        ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Retain
        ];

        public LeapForward() :
            base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext cc, CardPlay cardPlay)
        {
            await CardPileCmd.Draw(cc, 1m, base.Owner);
        }

        protected override async Task OnCounterDamaged(PlayerChoiceContext cc, Creature dealer)
        {
            await CardPileCmd.Draw(cc, base.DynamicVars.Cards.BaseValue, base.Owner);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Cards.UpgradeValueBy(1m); // 反击抽5张
        }
    }
}
