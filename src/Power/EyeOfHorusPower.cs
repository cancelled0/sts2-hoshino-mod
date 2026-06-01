using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Power
{
    public sealed class EyeOfHorusPower : PowerModel
    {
        //荷鲁斯之眼buff
        //你的回合开始时，对随机一名敌人施加一层weakpoint，你对weakpoint的目标造成的伤害+Amount%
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
            return 1m + base.Amount / 100m;
        }

        public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
        {
            if (side != base.Owner.Side)
            {
                return;
            }
            Flash();
            List<Creature> enemies = [.. base.CombatState.HittableEnemies.Where(e => e.IsAlive)];
            if (enemies.Count == 0)
            {
                return;
            }
            Creature target = base.Owner.Player.RunState.Rng.CombatTargets.NextItem(enemies);
            if (target != null)
            {
                await PowerCmd.Apply<WeakPointPower>(target, 1, base.Owner, null);
            }
        }
    }
}
