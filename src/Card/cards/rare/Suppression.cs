using hoshino_armed.src.Card;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace hoshino_armed.src.Card.cards.rare
{
    //压制
    //2c攻击，造成目标最大生命值25%的伤害（不超过30）
    public sealed class Suppression : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
             new DynamicVar("Rate", 25m),
             new DynamicVar("DamageCap", 30m)
            ];

        public Suppression() :
            base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
            decimal maxHp = cardPlay.Target.MaxHp;
            decimal damage = Math.Min(maxHp * DynamicVars["Rate"].BaseValue / 100m, DynamicVars["DamageCap"].BaseValue);

            await DamageCmd.Attack(damage)
                .FromCard(this)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars["Rate"].UpgradeValueBy(5m); // 25% -> 30%
            base.DynamicVars["DamageCap"].UpgradeValueBy(5m); // 30 -> 35
        }
    }
}
