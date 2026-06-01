using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;

namespace hoshino_armed.src.Card.cards.common
{
    /// 重踢 
    /// 保留，不能被打出。反击：受到伤害时，对伤害来源造成16点伤害，将一张伤口放入弃牌堆。
    public sealed class HeavyKick : HoshinoCardModel
    {
        public override bool IsCounterCard => true;

        protected override List<IHoverTip> ExtraHoverTips =>
           [
               HoverTipFactory.FromCard<Dazed>()
           ];

        protected override List<DynamicVar> CanonicalVars => [
            new DamageVar(16m, ValueProp.Move)
        ];

        public override List<CardKeyword> CanonicalKeywords => [
            CardKeyword.Retain
        ];

        public HeavyKick()
            : base(-1, CardType.Attack, CardRarity.Common, TargetType.Self)
        {
        }

        protected override async Task OnCounterDamaged(PlayerChoiceContext cc, Creature dealer)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .Targeting(dealer)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(cc);

            CardModel dazed = base.CombatState.CreateCard<Wound>(base.Owner);
            CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(dazed, PileType.Discard, addedByPlayer: true));
            await Cmd.Wait(0.5f);
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Damage.UpgradeValueBy(4m);
        }
    }
}
