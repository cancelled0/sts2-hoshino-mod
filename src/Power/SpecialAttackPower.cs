using hoshino_armed.src.Card;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace hoshino_armed.src.Power
{
    //奇袭，每回合你第一次触发反击牌时，抽两张牌
    public sealed class SpecialAttackPower : PowerModel, IHoshinoCounterPower
    {
        private const string _cards = "Cards";

        protected override List<DynamicVar> CanonicalVars => [
            new CardsVar(2)
        ];

        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        public async Task OnCounterTriggered(PlayerChoiceContext? cc, HoshinoCardModel.CounterTrigger trigger)
        {
            if (Amount <= 0 || cc == null)
                return;

            Flash();
            await CardPileCmd.Draw(cc, base.DynamicVars[_cards].BaseValue, base.Owner.Player!);
            await PowerCmd.Decrement(this);
        }

        public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
        {
            if (side != base.Owner.Side || Amount > 0)
                return;

            await PowerCmd.Apply<SpecialAttackPower>(base.Owner, 1m, base.Owner, null);
        }
    }
}
