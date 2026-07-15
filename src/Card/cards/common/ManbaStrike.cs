using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace hoshino_armed.src.Card.cards.common
{
    //肘击，
    //1c，造成9点伤害，移除目标的一个正面buff，消耗
    public sealed class ManbaStrike : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(9m, ValueProp.Move)
        ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Exhaust
            ];

        public ManbaStrike() :
            base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);

            var buffs = cardPlay.Target.Powers
                .Where(p => p.Type == PowerType.Buff)
                .ToList();

            if (buffs.Count > 0)
            {
                var toRemove = base.Owner.RunState.Rng.CombatCardSelection.NextItem(buffs);
                await PowerCmd.Remove(toRemove);
            }
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Damage.UpgradeValueBy(3m);
        }
    }
}
