using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace hoshino_armed.src.Card.cards.common
{

    //双重射击
    //1c攻击，造成6点伤害两次
    public sealed class BioShoot : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(6m, ValueProp.Move),
            new RepeatVar(2)
            ];

        public BioShoot() :
            base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
            { 
            }

        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardplay)
        {

            ArgumentNullException.ThrowIfNull(cardplay.Target, "cardPlay.Target");
            for (int i = 0; i < DynamicVars.Repeat.BaseValue; i++)
            {
                await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
             .FromCard(this) // 攻击来源
             .Targeting(cardplay.Target) // 攻击目标
             .WithHitFx("vfx/vfx_attack_slash") // 攻击特效
             .Execute(context); // 执行攻击效果
            }
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Damage.UpgradeValueBy(2m);//伤害+2
        }
     }
} 

