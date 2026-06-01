using hoshino_armed.src.Card;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Threading.Tasks;

namespace hoshino_armed.src.Power
{
    //反应装甲buff：反击时获得格挡，敌方回合结束时（玩家下回合开始前）移除
    public sealed class ReactiveArmourPower : PowerModel, IHoshinoCounterPower
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        public async Task OnCounterTriggered(PlayerChoiceContext? cc, HoshinoCardModel.CounterTrigger trigger)
        {
            await CreatureCmd.GainBlock(base.Owner, Amount, ValueProp.Unpowered, null);
        }

        public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
        {
            if (side != base.Owner.Side)
            {
                await PowerCmd.Remove(this);
            }
        }
    }
}