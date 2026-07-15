using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.common
{
    //拔枪射击
    //1c攻击，造成7点伤害，目标在本回合失去3点力量
    public sealed class Shoot : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(7m, ValueProp.Move),
            new PowerVar<ShootPower>(3m)
            ];

        public Shoot() :
            base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
         .FromCard(this)
         .Targeting(cardPlay.Target)
         .WithHitFx("vfx/vfx_attack_slash")
         .Execute(context);
            await PowerCmd.Apply<ShootPower>(cardPlay.Target, base.DynamicVars["ShootPower"].BaseValue, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Damage.UpgradeValueBy(1m);
            DynamicVars["ShootPower"].UpgradeValueBy(1m);
        }
    }
}
