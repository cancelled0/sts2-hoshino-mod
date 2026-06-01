using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Threading.Tasks;

namespace hoshino_armed.src.Power
{
    //弱点标记，配合其他卡使用
    public sealed class WeakPointPower : PowerModel
    {
        public override PowerType Type => PowerType.Debuff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        public override async Task AfterDamageReceived(
            PlayerChoiceContext choiceContext, Creature target, DamageResult result,
            ValueProp props, Creature? dealer, CardModel? cardSource)
        {
            if (props.IsPoweredAttack() && dealer != null && dealer.HasPower<HorriblePower>())
            {
                await PowerCmd.Remove(this);
            }
        }
    }
}
