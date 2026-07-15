using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Relic.relics
{
    /// <summary>
    /// 支援无人机：普通遗物。
    /// 你每在一回合内造成5次伤害，给予全体敌人一层易伤。
    /// </summary>
    public sealed class SupportDrone : RelicModel
    {
        private const int DamageThreshold = 5;

        private int _damageDealtThisTurn;

        public override RelicRarity Rarity => RelicRarity.Common;

        public override bool ShowCounter => true;

        public override int DisplayAmount => _damageDealtThisTurn;

        [SavedProperty]
        public int DamageDealtThisTurn
        {
            get => _damageDealtThisTurn;
            private set
            {
                AssertMutable();
                _damageDealtThisTurn = value;
                InvokeDisplayAmountChanged();
            }
        }

        public override async Task AfterDamageGiven(
            PlayerChoiceContext choiceContext,
            Creature? dealer,
            DamageResult result,
            ValueProp props,
            Creature target,
            CardModel? cardSource)
        {
            if (dealer != base.Owner.Creature)
                return;

            DamageDealtThisTurn++;

            if (DamageDealtThisTurn >= DamageThreshold)
            {
                DamageDealtThisTurn = 0;
                Flash();

                var enemies = base.Owner.Creature.CombatState?.HittableEnemies?.ToList();
                if (enemies == null || enemies.Count == 0)
                    return;

                foreach (var enemy in enemies)
                {
                    await PowerCmd.Apply<DamageIncreasePower>(enemy, 1m, base.Owner.Creature, null);
                }
            }
        }

        public override Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
        {
            if (side == base.Owner.Creature.Side)
            {
                DamageDealtThisTurn = 0;
            }
            return Task.CompletedTask;
        }
    }
}
