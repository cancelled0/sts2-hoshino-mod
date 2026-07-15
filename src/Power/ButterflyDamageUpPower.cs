using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Power
{
    /// <summary>
    /// 折翼蝴蝶的临时增伤效果。每层使你下一张攻击牌造成的伤害提高25%。
    /// 多张反击牌触发可叠加层数，打出攻击牌时消耗全部层数并获得总加成。
    /// </summary>
    public sealed class ButterflyDamageUpPower : PowerModel
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        /// <summary>
        /// 当前攻击牌触发时已消耗的层数，用于在本次攻击命令的持续期间提供伤害加成。
        /// </summary>
        private int _activeAmount;

        public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
        {
            if (_activeAmount <= 0)
                return 1m;

            if (dealer != base.Owner)
                return 1m;

            if (cardSource == null || cardSource.Type != CardType.Attack)
                return 1m;

            if (!props.IsPoweredAttack())
                return 1m;

            // 每层 +25%，多层层叠
            return 1m + 0.25m * _activeAmount;
        }

        public override async Task BeforeCardPlayed(CardPlay cardPlay)
        {
            if (cardPlay.Card.Owner.Creature != base.Owner)
                return;

            if (cardPlay.Card.Type != CardType.Attack)
                return;

            if (Amount <= 0)
                return;

            _activeAmount = (int)Amount;
            await PowerCmd.Remove(this);
        }

        public override Task AfterAttack(AttackCommand command)
        {
            _activeAmount = 0;
            return Task.CompletedTask;
        }
    }
}
