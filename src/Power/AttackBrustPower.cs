using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;

namespace hoshino_armed.src.Power
{
    //本回合攻击牌重放Amount次
   public sealed class AttackBrustPower : PowerModel
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
        {
            if (card.Owner.Creature != base.Owner)
            {
                return playCount;
            }
            if (card.Type != CardType.Attack)
            {
                return playCount;
            }
            return playCount + Amount;
        }

        //回合结束清除
        public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
        {
            if (side == base.Owner.Side)
            {
                await PowerCmd.Remove(this);
            }
        }
    }
}
