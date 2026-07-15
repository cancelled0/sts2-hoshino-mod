using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Relic.relics
{
    /// <summary>
    /// 黄金虾球：罕见遗物。
    /// 拾起时，增加35点最大生命值，然后失去26点生命。
    /// </summary>
    public sealed class GoldenShrimp : RelicModel
    {
        public override RelicRarity Rarity => RelicRarity.Uncommon;

        public override bool HasUponPickupEffect => true;

        protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
        {
            new MaxHpVar(35m),
            new HpLossVar(26m)
        };

        public override async Task AfterObtained()
        {
            await CreatureCmd.GainMaxHp(base.Owner.Creature, base.DynamicVars.MaxHp.BaseValue);
            await CreatureCmd.Damage(
                new ThrowingPlayerChoiceContext(),
                base.Owner.Creature,
                base.DynamicVars.HpLoss.BaseValue,
                ValueProp.Unblockable | ValueProp.Unpowered,
                null,
                null);
        }
    }
}
