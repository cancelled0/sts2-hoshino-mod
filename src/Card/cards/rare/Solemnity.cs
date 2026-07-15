using MegaCrit.Sts2.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace hoshino_armed.src.Card.cards.rare
{
    //肃穆
    //1c，失去6点生命，获得1点力量，获得11点格挡，移除自身所有负面效果，消耗
    public sealed class Solemnity : HoshinoCardModel
    {
        public override bool GainsBlock => true;

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Exhaust
            ];

        protected override List<DynamicVar> CanonicalVars => [
            new HpLossVar(6m),
            new BlockVar(11m, ValueProp.Move),
            new PowerVar<StrengthPower>(1m)
            ];

        public Solemnity():
            base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
            {
            }

        protected override async Task OnPlay (PlayerChoiceContext context, CardPlay cardPlay)
        {
            await CreatureCmd.Damage(context, base.Owner.Creature, base.DynamicVars.HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this);
            await PowerCmd.Apply<StrengthPower>(cardPlay.Target, base.DynamicVars["StrengthPower"].BaseValue, base.Owner.Creature, this);
            await CreatureCmd.GainBlock(cardPlay.Target, base.DynamicVars.Block.BaseValue, ValueProp.Move, cardPlay);
            foreach (PowerModel power in cardPlay.Target.Powers.ToList())
            {
                if (power.Type == PowerType.Debuff)
                {
                    await PowerCmd.Remove(power);
                }
            }
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.HpLoss.UpgradeValueBy(-1m);
            base.DynamicVars.Block.UpgradeValueBy(2m);
            base.DynamicVars["StrengthPower"].UpgradeValueBy(1m);//2点力量，13格挡
        }
        
    }
}
