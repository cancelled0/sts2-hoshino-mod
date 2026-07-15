using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;

namespace hoshino_armed.src.Card.cards.uncommon
{
    //威压，2c能力
    //拥有WeakPoint的敌人，在其回合开始时获得一层虚弱
    public sealed class Overwhelming : HoshinoCardModel
    {
        public Overwhelming() :
            base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await PowerCmd.Apply<OverwhelmingPower>(cardPlay.Target, 1m, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            base.EnergyCost.UpgradeBy(-1);
        }
    }
}
