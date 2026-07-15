using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace hoshino_armed.src.Card.cards.statues
{
    //往昔之影
    //不能被打出，虚无，抽到这张牌时，获得15层BlindPower
    public sealed class Shadows : HoshinoCardModel
    {
        public override int MaxUpgradeLevel => 0;

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Unplayable,
            CardKeyword.Ethereal
        ];

        protected override List<DynamicVar> CanonicalVars => [
            new PowerVar<BlindPower>(15m)
        ];

        public Shadows()
            : base(-1, CardType.Status, CardRarity.Status, TargetType.None)
        {
        }

        public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
        {
            if (card == this && Owner?.Creature != null)
            {
                await PowerCmd.Apply<BlindPower>(Owner.Creature, base.DynamicVars["BlindPower"].BaseValue, Owner.Creature, this);
            }
        }
    }
}
