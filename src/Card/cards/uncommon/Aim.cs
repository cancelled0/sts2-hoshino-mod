using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using hoshino_armed.src.Power;

namespace hoshino_armed.src.Card.cards.uncommon
{
    //瞄准
    //1c，抽一张牌，消耗手中所有状态牌，下一次攻击不会击空
    public sealed class Aim : HoshinoCardModel
    {
        public Aim() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CardPileCmd.Draw(choiceContext, 1m, base.Owner);

            var statusCards = PileType.Hand.GetPile(base.Owner).Cards
                .Where(c => c.Type == CardType.Status)
                .ToList();
            foreach (var card in statusCards)
            {
                await CardCmd.Exhaust(choiceContext, card);
            }

            await PowerCmd.Apply<AimPower>(base.Owner.Creature, 1m, base.Owner.Creature, this);
        }

        protected override void OnUpgrade() {
            AddKeyword(CardKeyword.Retain);
        }
    }
}
