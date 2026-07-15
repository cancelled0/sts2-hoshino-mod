using hoshino_armed.src.Card;
using System;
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
    //背水一战
    //1c攻击，造成等同于你已经失去的生命值0.75倍的伤害，失去3点生命
    public sealed class FightToDeath: HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
             new DynamicVar("Rate", 0.75m),
             new HpLossVar(3m)
            ];
        public FightToDeath() :
            base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
            { 
            }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) 
        {
            decimal CurrentHp = Owner.Creature.CurrentHp;
            decimal MaxHp = Owner.Creature.MaxHp;
            decimal Damage =(MaxHp - CurrentHp) * DynamicVars["Rate"].BaseValue;

            await DamageCmd.Attack(Damage)
            .FromCard(this) // 攻击来源
            .Targeting(cardPlay.Target) // 攻击目标
            .WithHitFx("vfx/vfx_attack_slash") // 攻击特效
            .Execute(choiceContext); // 执行攻击效果

            await CreatureCmd.Damage(choiceContext, base.Owner.Creature, base.DynamicVars.HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars["Rate"].UpgradeValueBy(0.25m);//1倍失去生命值
        }
    }

}
