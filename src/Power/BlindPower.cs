using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Power
{
    public sealed class BlindPower : PowerModel
    {
        //持有者攻击时，有Amount%的概率击空；若持有者拥有AimPower则不会击空
        public override PowerType Type => PowerType.Debuff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
        {
            if (dealer != base.Owner)
            {
                return 1m;
            }
            if (!props.IsPoweredAttack())
            {
                return 1m;
            }
            if (dealer.HasPower<AimPower>())
            {
                return 1m;
            }
            if (base.CombatState.RunState.Rng.Niche.NextFloat() * 100f < (float)base.Amount)
            {
                return 0m;
            }
            return 1m;
        }

        public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
        {
            if (side == CombatSide.Enemy)
            {
                await PowerCmd.TickDownDuration(this);
            }
        }
    }
}
