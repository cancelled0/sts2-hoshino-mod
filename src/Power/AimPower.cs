using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Power
{
    //标记power，仅用于BlindPower判定：持有AimPower时攻击不会击空
    //每次攻击消耗一层，层数归零时自动移除
    public sealed class AimPower : PowerModel
    {
        private bool _consumed;

        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        public override Task BeforeAttack(AttackCommand command)
        {
            _consumed = false;
            if (Amount <= 0 || command.Attacker != base.Owner || !command.DamageProps.IsPoweredAttack())
                return Task.CompletedTask;
            _consumed = true;
            return Task.CompletedTask;
        }

        public override async Task AfterAttack(AttackCommand command)
        {
            if (_consumed)
            {
                _consumed = false;
                await PowerCmd.Decrement(this);
            }
        }
    }
}
