using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace hoshino_armed.src.Power
{
    public sealed class MoreMorePower : PowerModel
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        protected override List<DynamicVar> CanonicalVars => [
            new HealVar(Amount)
            ];

        public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
        {
            if (creature != Owner)
            {
                return;
            }
            if (Amount <= 0)
            {
                return;
            }
            if  (delta >= 0)
            {
                return;
            }

            if (!base.Owner.IsDead)
            {
                decimal healHp = base.DynamicVars.Heal.BaseValue;
                Flash();
                await CreatureCmd.Heal(base.Owner, healHp);
            }
        }
    }
}
