using hoshino_armed.src.Card;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.common
{
    // 爆甲
    // 1c，失去所有格挡，对所有敌人造成等同于失去格挡值双倍的伤害
    public sealed class BreakArmor : HoshinoCardModel
    {
        public BreakArmor() :
            base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            decimal lossBlock = base.Owner.Creature.Block;

            await DamageCmd.Attack(lossBlock * 2m)
                .FromCard(this)
                .TargetingAllOpponents(base.CombatState)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(context);

            await CreatureCmd.LoseBlock(base.Owner.Creature, lossBlock);
        }

        protected override void OnUpgrade()
        {
            base.EnergyCost.UpgradeBy(-1); // 0c
        }
    }
}
