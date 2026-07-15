using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.common
{
    //集中突破
    //1c攻击，造成8点伤害，目标有weakpoint时：对其他敌人造成等量伤害，目标的weakpoint层数-1
    public sealed class BreakThrough : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(8m, ValueProp.Move)
        ];

        public BreakThrough() :
            base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

            await using AttackContext context = await AttackCommand.CreateContextAsync(base.CombatState, this);
            List<DamageResult> list = (await CreatureCmd.Damage(choiceContext, cardPlay.Target,
                base.DynamicVars.Damage.BaseValue, ValueProp.Move, this)).ToList();
            context.AddHit(list);

            DamageResult damageResult = list.FirstOrDefault();
            if (damageResult != null && cardPlay.Target.HasPower<WeakPointPower>())
            {
                // 对其他敌人造成等量伤害
                List<Creature> otherEnemies = [.. base.CombatState.GetTeammatesOf(damageResult.Receiver).Where(e => e.IsHittable && e != cardPlay.Target)];

                if (otherEnemies.Count > 0)
                {
                    context.AddHit(await CreatureCmd.Damage(choiceContext, otherEnemies,
                        damageResult.TotalDamage + damageResult.OverkillDamage,
                        ValueProp.Unpowered | ValueProp.Move, base.Owner.Creature, this));
                }

                // WeakPoint层数-1
                WeakPointPower weakPoint = cardPlay.Target.GetPower<WeakPointPower>();
                if (weakPoint != null)
                {
                    await PowerCmd.Decrement(weakPoint);
                }
            }
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Damage.UpgradeValueBy(3m);
        }
    }
}
