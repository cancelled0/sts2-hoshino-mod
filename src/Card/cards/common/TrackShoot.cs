using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hoshino_armed.src.Card.cards.common
{
    //追踪射击
    //造成3点伤害，给予一层weakpoint，给予一层易伤
    public sealed class TrackShoot : HoshinoCardModel{

        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(3m, ValueProp.Move),
            new PowerVar<WeakPointPower>(1m)
            ];

        public TrackShoot() :
            base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
                .FromCard(this).Targeting(cardPlay.Target)
                .Execute(choiceContext);
            await PowerCmd.Apply<WeakPointPower>(cardPlay.Target, base.DynamicVars["WeakPointPower"].BaseValue, base.Owner.Creature, this);
            await PowerCmd.Apply<VulnerablePower>(cardPlay.Target, 1m, base.Owner.Creature, this);
        }

        protected override void OnUpgrade() 
        {
            base.DynamicVars["WeakPointPower"].UpgradeValueBy(1m);
        }
    }
}
