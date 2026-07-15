using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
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
    //收获日
    //1c攻击,对所有敌人造成3点伤害3次，每有一次未被格挡的攻击，获得4金币，消耗
    public sealed class PayDay : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(3m, ValueProp.Move),
            new RepeatVar(3),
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
            await using var attackContext = await AttackCommand.CreateContextAsync(CombatState, this);

            for (int i = 0; i < DynamicVars.Repeat.BaseValue; i++)
            {
                foreach (var enemy in enemies)
                {
                    var results = (await CreatureCmd.Damage(context, enemy, base.DynamicVars.Damage.BaseValue, ValueProp.Move, this)).ToList();
                    attackContext.AddHit(results);
                    var result = results.FirstOrDefault();
                    if (result != null && result.UnblockedDamage > 0)
                    {
                        await PlayerCmd.GainGold(
                            base.DynamicVars.Gold.BaseValue,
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
