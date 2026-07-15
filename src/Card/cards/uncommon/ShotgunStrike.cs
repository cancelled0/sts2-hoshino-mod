using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.uncommon
{
    //霰弹轰击
    //2c，对所有敌人造成11点伤害，至少有一个敌人存在弱点标记：击晕所有带有弱点标记的敌人并清除弱点标记，消耗这张牌
    public sealed class ShotgunStrike : HoshinoCardModel
    {
        protected override bool ShouldGlowGoldInternal => base.CombatState?.HittableEnemies.Any((Creature e) => e.HasPower<WeakPointPower>()) ?? false;

        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(11m, ValueProp.Move)
        ];

        public ShotgunStrike()
            : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .TargetingAllOpponents(base.CombatState)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);

            var weakPointTargets = base.CombatState.HittableEnemies
                .Where(e => e.HasPower<WeakPointPower>())
                .ToList();

            if (weakPointTargets.Count > 0)
            {
                foreach (var enemy in weakPointTargets)
                {
                    await CreatureCmd.Stun(enemy);
                    await PowerCmd.Remove<WeakPointPower>(enemy);
                }
                await CardCmd.Exhaust(choiceContext, this);
            }
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Damage.UpgradeValueBy(3m);
        }
    }
}
