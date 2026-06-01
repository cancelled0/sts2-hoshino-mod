using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;
using hoshino_armed.src.Card.cards.statues;

namespace hoshino_armed.src.Power
{
    public sealed class HorriblePower : PowerModel
    {
        //持有这个效果时，在每回合结束时，将一张shadow洗入弃牌堆
        //你攻击带有weakpoint的目标时，造成（1+Amount）*weakpoint倍的伤害
        private const string _damageIncrease = "DamageIncrease";

        protected override List<DynamicVar> CanonicalVars => [
            new DynamicVar(_damageIncrease, Amount)
            ];

        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
        {
            if (target == null || !target.HasPower<WeakPointPower>())
            {
                return 1m;
            }
            if (dealer != base.Owner)
            {
                return 1m;
            }
            if (!props.IsPoweredAttack())
            {
                return 1m;
            }
            
            int Basecount = (1+base.DynamicVars[_damageIncrease].IntValue)* target.GetPowerAmount<WeakPointPower>();
            return Basecount;
        }

        public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
        {
            if (side != base.Owner.Side || base.Owner.Player == null)
                return;

            CardModel card = base.CombatState.CreateCard<Shadows>(base.Owner.Player);
            CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Discard, addedByPlayer: true));
            await Cmd.Wait(0.5f);
        }
    }
}
