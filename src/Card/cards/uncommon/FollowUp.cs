using System.Collections.Generic;
using System.Threading.Tasks;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands.Builders;

namespace hoshino_armed.src.Card.cards.uncommon
{
    /// 乘胜追击
    /// 不能被打出，保留，反击：任意反击牌触发时，对所有敌人造成2点伤害3次，直到下个回合结束，所有敌人受到的伤害+4
    public sealed class FollowUp : HoshinoCardModel
    {
        public override bool IsCounterCard => true;

        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(2m, ValueProp.Move),
            new RepeatVar(3),
            new PowerVar<DamageIncreasePower>(4m)
        ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Retain
        ];

        public FollowUp()
            : base(-1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
        {
        }

        protected override async Task OnCounterTriggered(PlayerChoiceContext? cc, CounterTrigger trigger)
        {
            if (cc != null)
            {
                for (int i = 0; i < DynamicVars.Repeat.BaseValue; i++)
                {
                    await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                        .FromCard(this)
                        .TargetingAllOpponents(CombatState)
                        .WithHitFx("vfx/vfx_attack_slash")
                        .Execute(cc);
                }
            }

            foreach (var enemy in base.CombatState.HittableEnemies)
            {
                await PowerCmd.Apply<DamageIncreasePower>(enemy, base.DynamicVars["DamageIncreasePower"].BaseValue, base.Owner.Creature, this);
            }
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Damage.UpgradeValueBy(1m);
            DynamicVars["DamageIncreasePower"].UpgradeValueBy(1m);
        }
    }
}
