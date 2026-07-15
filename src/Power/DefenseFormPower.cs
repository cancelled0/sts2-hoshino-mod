using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Power
{
    /// <summary>
    /// 防御姿态：从卡牌中获得的格挡提高25%。
    /// 下一回合开始时自动退出防御姿态并进入攻击姿态。
    /// 防御姿态下，你的回合外无法触发反击牌。
    /// 进入防御姿态时，自动退出攻击形态。
    /// </summary>
    public sealed class DefenseFormPower : PowerModel
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        /// <summary>
        /// 提高25%从卡牌中获得的格挡。
        /// </summary>
        public override decimal ModifyBlockMultiplicative(Creature target, decimal block, ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
        {
            if (base.Owner != target)
                return 1m;

            if (!props.IsPoweredCardOrMonsterMoveBlock())
                return 1m;

            return 1.25m;
        }

        /// <summary>
        /// 下一回合开始时自动退出防御姿态，进入攻击姿态。
        /// </summary>
        public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
        {
            if (side != base.Owner.Side)
                return;

            await PowerCmd.Remove(this);
            await PowerCmd.Apply<AttackFormPower>(base.Owner, 1, base.Owner, null);
        }
    }
}
