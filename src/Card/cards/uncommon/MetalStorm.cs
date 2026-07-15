using hoshino_armed.src.Card;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.uncommon
{
    //金属风暴
    //Xc，对随机敌人造成5点伤害2X次
    public sealed class MetalStorm : HoshinoCardModel
    {
        protected override bool HasEnergyCostX => true;

        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(5m, ValueProp.Move),
            new RepeatVar(0)
            ];

        public MetalStorm():
            base(0, CardType.Attack, CardRarity.Uncommon, TargetType.RandomEnemy)
        {
        }
        
        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            //攻击2x次
            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).WithHitCount(2*ResolveEnergyXValue()+(int)base.DynamicVars.Repeat.BaseValue).FromCard(this)
            .TargetingRandomOpponents(base.CombatState)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(context);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Repeat.UpgradeValueBy(2m);//2x+2次
        }
    }
}
