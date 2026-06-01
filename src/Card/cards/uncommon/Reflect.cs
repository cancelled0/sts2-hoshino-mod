using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands.Builders;

namespace hoshino_armed.src.Card.cards.uncommon
{
    /// 肌肉记忆 
    /// 保留，造成2点伤害2次。反击：受到伤害时，造成2点伤害2次，这张卡返回你的手牌。
    public sealed class Reflect : HoshinoCardModel
    {
        public override bool IsCounterCard => true;

        protected override PileType CounterResultPile => PileType.Hand;

        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(2m, ValueProp.Move),
            new RepeatVar(2)
        ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Retain
        ];

        public Reflect()
            : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            for (int i = 0; i < DynamicVars.Repeat.BaseValue; i++)
            {
                await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                    .FromCard(this)
                    .Targeting(cardPlay.Target)
                    .WithHitFx("vfx/vfx_attack_slash")
                    .Execute(context);
            }
        }

        protected override async Task OnCounterDamaged(PlayerChoiceContext cc, Creature dealer)
        {
            for (int i = 0; i < DynamicVars.Repeat.BaseValue; i++)
            {
                await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                    .FromCard(this)
                    .Targeting(dealer)
                    .WithHitFx("vfx/vfx_attack_slash")
                    .Execute(cc);
            }
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Repeat.UpgradeValueBy(1);
        }
    }
}
