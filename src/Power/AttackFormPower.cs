using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;

namespace hoshino_armed.src.Power
{
    /// <summary>
    /// 攻击形态：Hoshino 的默认形态，无特殊效果。
    /// 每场战斗开始时携带，用于与防御姿态互斥。
    /// </summary>
    public sealed class AttackFormPower : PowerModel
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;
    }
}
