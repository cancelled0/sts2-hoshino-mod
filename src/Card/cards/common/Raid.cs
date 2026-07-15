using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
using System;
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
    //奔袭
    //1c，造成7点伤害。抽一张牌，目标持有weakpoint时：weakpoint-1，额外抽两张牌
    public sealed class Raid : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(7m, ValueProp.Move)
        ];

        public Raid() :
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

            await CardPileCmd.Draw(choiceContext, 1m, base.Owner);

            if (cardPlay.Target.HasPower<WeakPointPower>())
            {
                var weakPoint = cardPlay.Target.GetPower<WeakPointPower>();
                if (weakPoint != null)
                    await PowerCmd.Decrement(weakPoint);

                await CardPileCmd.Draw(choiceContext, 2m, base.Owner);
            }
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.Damage.UpgradeValueBy(3m);
        }
    }
}
