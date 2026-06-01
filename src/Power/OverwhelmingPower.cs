using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Linq;
using System.Threading.Tasks;

namespace hoshino_armed.src.Power
{
    //威压，拥有WeakPoint的敌人，在其回合开始时获得一层虚弱
    public sealed class OverwhelmingPower : PowerModel
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
        {
            if (side != CombatSide.Enemy)
                return;

            foreach (var enemy in base.CombatState.HittableEnemies.Where(e => e.IsAlive && e.HasPower<WeakPointPower>()))
            {
                await PowerCmd.Apply<WeakPower>(enemy, Amount, base.Owner, null);
            }
        }
    }
}
