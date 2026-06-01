using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace hoshino_armed.src.Power
{
   //灼烧
   //效果：当目标失去生命时，受到amont点伤害，然后amont-1
   public sealed class BurnedPower : PowerModel
    {
        public override PowerType Type => PowerType.Debuff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(Amount, ValueProp.Move)
            ];

        private bool _isProcessing;

       public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext,
           Creature target,
           DamageResult result,
           ValueProp props,
           Creature? dealer,
           CardModel? cardSource)
        {
            if (_isProcessing || target != base.Owner || result.UnblockedDamage <= 0)
            {
                return;
            }

            _isProcessing = true;
            var damage = base.DynamicVars.Damage;
            await CreatureCmd.Damage(choiceContext, base.Owner, damage.BaseValue, damage.Props, null, null);
            await PowerCmd.Decrement(this);
            _isProcessing = false;
        }
    }
}
