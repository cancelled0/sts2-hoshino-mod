using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands.Builders;
using hoshino_armed.src.Card;

namespace hoshino_armed.src.Card.cards.common
{
    /// 振地 
    /// 保留，不能被打出，反击：受到伤害时，对所有敌人造成8点伤害
    public sealed class HitTheGround : HoshinoCardModel
    {
        public override bool IsCounterCard => true;

        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(8m, ValueProp.Move)
        ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Retain,
            CardKeyword.Unplayable
        ];

        public HitTheGround()
            : base(-1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
        {
        }

        protected override async Task OnCounterDamaged(PlayerChoiceContext cc, Creature dealer)
        {
            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .TargetingAllOpponents(CombatState)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(cc);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Damage.UpgradeValueBy(2m);
        }
    }
}
