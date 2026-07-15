using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace hoshino_armed.src.Card.cards.uncommon
{
    //裸衣
    //1c技能，在这一回合，你的攻击牌会额外打出一次，你的技能牌费用+1
    public sealed class TakeOff : HoshinoCardModel
    {
        public TakeOff():
            base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) 
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            await PowerCmd.Apply<SkillCostUpPower>(cardPlay.Target, 1m, base.Owner.Creature, this);
            await PowerCmd.Apply<AttackBrustPower>(cardPlay.Target, 1m, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            AddKeyword(CardKeyword.Retain);
        }
            
    }
}
