using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace hoshino_armed.src.Card.cards.uncommon
{
    //磨砺
    //不能被打出，保留，反击：当你失去生命时，获得一层荆棘，获得6点活力
    public sealed class Sharpen : HoshinoCardModel
    {
        public override bool IsCounterCard => true;

        public override CounterTrigger Trigger => CounterTrigger.OnHpLost;

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Retain,
            CardKeyword.Unplayable
        ];

        protected override List<DynamicVar> CanonicalVars => [
            new PowerVar<ThornsPower>(1m),
            new PowerVar<VigorPower>(6m)
        ];

        public Sharpen()
            : base(-1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
        {
        }

        protected override async Task OnCounterHpLost(decimal delta)
        {
            await PowerCmd.Apply<ThornsPower>(base.Owner.Creature, base.DynamicVars["ThornsPower"].BaseValue, base.Owner.Creature, this);
            await PowerCmd.Apply<VigorPower>(base.Owner.Creature, base.DynamicVars["VigorPower"].BaseValue, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars["ThornsPower"].UpgradeValueBy(1m);//2层荆棘
        }
    }
}
