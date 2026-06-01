using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;


namespace hoshino_armed.src.Power
{
    //技能牌的费用在一回合内+Amount点
    public sealed class SkillCostUpPower : PowerModel
	{
        public override PowerType Type => PowerType.Debuff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override bool IsInstanced => false;

        public override bool AllowNegative => false;

        public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
        {
            modifiedCost = originalCost;
            if (Amount == 0) return false;
            if (card.Owner.Creature != base.Owner)
            {
                return false;
            }
            if (card.Type != CardType.Skill)
            {
                return false;
            }
            modifiedCost = originalCost + Amount;
            return true;
        }

        //回合结束清除
        public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
        {
            if (side == base.Owner.Side)
            {
                await PowerCmd.Remove(this);
            }
        }
    }
}
