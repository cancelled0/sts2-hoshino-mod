using hoshino_armed.src.Card;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;

namespace hoshino_armed.src.Power
{
    //打出反击牌时，直到下回合，获得Amount点力量
    public sealed class AfterActPower : PowerModel, IHoshinoCounterPower
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        public async Task OnCounterTriggered(PlayerChoiceContext? cc, HoshinoCardModel.CounterTrigger trigger)
        {
            await PowerCmd.Apply<AfterActsTempPower>(base.Owner, Amount, base.Owner, null);
        }

    }
}
