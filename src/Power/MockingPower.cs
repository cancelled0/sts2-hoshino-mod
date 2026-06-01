using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Linq;
using System.Threading.Tasks;

namespace hoshino_armed.src.Power
{
    // 嘲讽能力
    // 在你的回合结束时，给予所有敌人 DamageIncreasePower（受击伤害+Amount）
    public sealed class MockingPower : PowerModel
    {
        public override PowerType Type => PowerType.Buff;
        public override PowerStackType StackType => PowerStackType.Counter;
        public override bool IsInstanced => false;
        public override bool AllowNegative => false;

        public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
        {
            if (side != CombatSide.Player)
                return;

            foreach (var enemy in base.CombatState.HittableEnemies.Where(e => e.IsAlive))
            {
                await PowerCmd.Apply<DamageIncreasePower>(enemy, Amount, base.Owner, null);
            }
        }
    }
}
