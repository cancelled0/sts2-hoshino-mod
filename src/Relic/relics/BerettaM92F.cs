using System.Linq;
using System.Threading.Tasks;
using hoshino_armed.src.Card;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Rooms;

namespace hoshino_armed.src.Relic.relics
{
    /// <summary>
    /// 伯莱塔M92F：Hoshino 的初始遗物。
    /// 每当你触发一张反击牌，对一名随机敌人造成3点伤害。
    /// </summary>
    public sealed class BerettaM92F : RelicModel, ICounterRelic
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        protected override System.Collections.Generic.IEnumerable<DynamicVar> CanonicalVars =>
            new DynamicVar[] { new DamageVar(3m, ValueProp.Move) };

        public async Task OnCounterTriggered(PlayerChoiceContext? cc, HoshinoCardModel.CounterTrigger trigger, HoshinoCardModel card)
        {
            var combatState = base.Owner.Creature.CombatState;
            if (combatState == null)
                return;

            var enemies = combatState.HittableEnemies.ToList();
            if (enemies.Count == 0)
                return;

            Flash();
            var target = base.Owner.RunState.Rng.CombatTargets.NextItem(enemies);
            var context = cc ?? new ThrowingPlayerChoiceContext();
            await CreatureCmd.Damage(
                context,
                target,
                base.DynamicVars.Damage.BaseValue,
                ValueProp.Move,
                base.Owner.Creature,
                null);
        }
    }
}
