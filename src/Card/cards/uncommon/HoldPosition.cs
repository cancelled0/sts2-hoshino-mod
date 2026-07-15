using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.uncommon
{
    /// <summary>
    /// 据守
    /// 1c蓝色 uncommon 技能牌，丢弃手中所有反击牌，每丢弃一张获得3点格挡，进入防御姿态。
    /// 升级后每丢弃一张获得4点格挡。
    /// </summary>
    public sealed class HoldPosition : HoshinoCardModel
    {
        public override bool GainsBlock => true;

        protected override List<DynamicVar> CanonicalVars => [
            new BlockVar(3m, ValueProp.Move)
        ];

        public HoldPosition() :
            base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            var counterCards = PileType.Hand.GetPile(base.Owner).Cards
                .OfType<HoshinoCardModel>()
                .Where(c => c.IsCounterCard)
                .ToList();

            if (counterCards.Count > 0)
            {
                await CardCmd.Discard(choiceContext, counterCards);
                await CreatureCmd.GainBlock(
                    base.Owner.Creature,
                    DynamicVars.Block.BaseValue * counterCards.Count,
                    ValueProp.Move,
                    cardPlay);
            }

            await PowerCmd.Remove<AttackFormPower>(base.Owner.Creature);
            await PowerCmd.Apply<DefenseFormPower>(base.Owner.Creature, 1m, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Block.UpgradeValueBy(1m);
        }
    }
}
