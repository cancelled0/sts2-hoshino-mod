using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using hoshino_armed.src.Power;

namespace hoshino_armed.src.Card.cards.ancient
{
    //荷鲁斯之眼
    //1c，获得25层荷鲁斯之眼
    public sealed class EyeOfHorus : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new DynamicVar("EyeOfHorusPower", 25m)
        ];

        public EyeOfHorus():
            base(1, CardType.Power, CardRarity.Ancient, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
        {
            await PowerCmd.Apply<EyeOfHorusPower>(base.Owner.Creature, base.DynamicVars["EyeOfHorusPower"].BaseValue, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars["EyeOfHorusPower"].UpgradeValueBy(10m);
        }
    }
}