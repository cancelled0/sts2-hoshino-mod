using System.Collections.Generic;
using System.Threading.Tasks;
using hoshino_armed.src.Power;
using hoshino_armed.src.Relic.relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace hoshino_armed.src.Relic.mechanics
{
    /// <summary>
    /// Hoshino 姿态机制隐藏遗物。
    /// 不会显示在遗物栏，不会作为普通遗物掉落，不可交易。
    /// 负责每场战斗开始时根据是否拥有充气鲸鱼切换姿态。
    /// </summary>
    public sealed class HoshinoStanceManager : RelicModel
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        public override bool IsAllowedInShops => false;

        protected override string IconBaseName => "hoshino_stance_manager";

        public override async Task AfterRoomEntered(AbstractRoom room)
        {
            if (room is not CombatRoom)
                return;

            var creature = base.Owner.Creature;
            if (creature == null)
                return;

            await PowerCmd.Remove<AttackFormPower>(creature);
            await PowerCmd.Remove<DefenseFormPower>(creature);

            if (base.Owner.GetRelic<InflatableWhale>() != null)
                await PowerCmd.Apply<DefenseFormPower>(creature, 1m, creature, null);
            else
                await PowerCmd.Apply<AttackFormPower>(creature, 1m, creature, null);
        }
    }
}
