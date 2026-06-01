using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace hoshino_armed.src.Card.cards.rare
{
    //1c攻击,对所有敌人造成3点伤害3次，每有一次未被格挡的攻击，获得4金币，消耗
    public sealed class PayDay : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(3m, ValueProp.Move),
            new GoldVar("Gold", 4)
            ];

        public override List<CardKeyword> CanonicalKeywords => [
                CardKeyword.Exhaust
            ];

        public PayDay() :
            base(1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
        { 
        }
        
        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            if (CombatState == null) return;

            var enemies = CombatState.Enemies.Where(e => e.IsAlive).ToList();
            //遍历所有敌人3次，检查是否实际造成了伤害
            for (int i = 0; i < 3; i++)
            {
                foreach (var enemy in enemies)
                {
                    decimal HpBefore = enemy.CurrentHp;
                await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
                .FromCard(this) // 攻击来源
                .Targeting(enemy) // 攻击目标
                .WithHitFx("vfx/vfx_attack_slash") // 攻击特效
                .Execute(context); // 执行攻击效果

                    decimal HpChange = HpBefore - enemy.CurrentHp;
                    if (HpChange > 0)
                    {
                        await PlayerCmd.GainGold(
                            (decimal)base.DynamicVars.Gold.BaseValue,
                                base.Owner
                        );
                    }
                }
            }
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Damage.UpgradeValueBy(1m);//加1伤害，加1金币
            base.DynamicVars.Gold.UpgradeValueBy(1m);
        }


    }
}
