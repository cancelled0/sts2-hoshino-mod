using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using hoshino_armed.src.Power;

namespace hoshino_armed.src.Card.cards.ancient
{
    // 复仇
    // 0c，保留，抽1张牌，给予所有敌人2层易伤
    // 反击：受到伤害时，对所有敌人造成7点伤害3次，给予所有敌人5层灼烧
    public sealed class Revenge : HoshinoCardModel
    {
        public override bool IsCounterCard => true;

        protected override List<DynamicVar> CanonicalVars => [
            new PowerVar<VulnerablePower>(2m),
            new DamageVar(5m, ValueProp.Move),
            new RepeatVar(3),
            new PowerVar<BurnedPower>(4m),
        ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Retain
        ];

        protected override PileType CounterResultPile => PileType.Discard;

        public Revenge()
            : base(0, CardType.Skill, CardRarity.Ancient, TargetType.AllEnemies)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            await CardPileCmd.Draw(context, 1m, base.Owner);
            await PowerCmd.Apply<VulnerablePower>( 
                base.CombatState.HittableEnemies,
                DynamicVars.Vulnerable.BaseValue,
                base.Owner.Creature,
                this);
        }

        protected override async Task OnCounterDamaged(PlayerChoiceContext cc, Creature dealer)
        {
            for (int i = 0; i < DynamicVars.Repeat.BaseValue; i++)
            {
                await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                    .FromCard(this)
                    .TargetingAllOpponents(CombatState)
                    .WithHitFx("vfx/vfx_attack_slash")
                    .Execute(cc);
            }

            foreach (var enemy in CombatState.HittableEnemies.Where(e => e.IsAlive))
            {
                await PowerCmd.Apply<BurnedPower>(enemy, DynamicVars["BurnedPower"].BaseValue, base.Owner.Creature, this);
            }
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Vulnerable.UpgradeValueBy(1m); 
            DynamicVars.Damage.UpgradeValueBy(2m); 
            DynamicVars["BurnedPower"].UpgradeValueBy(1m); 
        }
    }
}
