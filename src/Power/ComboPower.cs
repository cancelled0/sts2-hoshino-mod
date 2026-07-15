using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using hoshino_armed.src.Card;

namespace hoshino_armed.src.Power
{
    /// <summary>
    /// 一次性能力：下一张反击牌额外触发一次。层数归零时自动移除。
    /// </summary>
    public sealed class ComboPower : PowerModel, IHoshinoCounterPower
    {
        private bool _consumed;

        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        public void BeforeCounterTrigger(HoshinoCardModel card, HoshinoCardModel.CounterTrigger trigger)
        {
            _consumed = false;
            if (Amount <= 0) return;
            _consumed = true;
            card.AddCounterRepeatBonus(1);
        }

        public async Task OnCounterTriggered(PlayerChoiceContext? cc, HoshinoCardModel.CounterTrigger trigger)
        {
            if (_consumed)
            {
                _consumed = false;
                Flash();
                await PowerCmd.Decrement(this);
            }
        }
    }
}
