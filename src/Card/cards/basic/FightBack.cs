using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands.Builders;

namespace hoshino_armed.src.Card.cards.basic
{
    /// 还击 
    /// 不能被打出，保留，反击：受到攻击时，对伤害来源造成10点伤害
    public sealed class FightBack : HoshinoCardModel
    {
        public override bool IsCounterCard => true;

        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(10m, ValueProp.Move)
        ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Unplayable,
            CardKeyword.Retain
        ];

        public FightBack()
            : base(-1, CardType.Attack, CardRarity.Basic, TargetType.Self)
        {
        }

        protected override async Task OnCounterDamaged(PlayerChoiceContext cc, Creature dealer)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .Targeting(dealer)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(cc);
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Damage.UpgradeValueBy(3m);
        }
    }
}
