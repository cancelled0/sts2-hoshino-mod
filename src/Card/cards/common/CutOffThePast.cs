using hoshino_armed.src.Card;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace hoshino_armed.src.Card.cards.common
{
    //斩断过去
    //0c技能，失去3点生命，抽一张牌，选择手牌中的一张牌打出并消耗
    public sealed class CutOffThePast : HoshinoCardModel
    {
        protected override List<DynamicVar> CanonicalVars => [
            new HpLossVar(3m)
        ];

        public CutOffThePast() :
            base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
        {
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            // 失去3点生命
            await CreatureCmd.Damage(choiceContext, base.Owner.Creature,
                base.DynamicVars.HpLoss.BaseValue,
                ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this);

            // 抽一张牌
            await CardPileCmd.Draw(choiceContext, 1m, base.Owner);

            // 选择手牌中的一张牌打出并消耗（排除自身）
            var selectableCards = PileType.Hand.GetPile(base.Owner).Cards
                .Where(c => c != this)
                .ToList();

            if (selectableCards.Count == 0)
                return;

            CardSelectorPrefs prefs = new CardSelectorPrefs(base.SelectionScreenPrompt, 1);
            CardModel selectedCard = (await CardSelectCmd.FromSimpleGrid(
                choiceContext, selectableCards, base.Owner, prefs)).FirstOrDefault();

            if (selectedCard != null)
            {
                await CardPileCmd.Add(selectedCard, PileType.Play);
                selectedCard.ExhaustOnNextPlay = true;
                await CardCmd.AutoPlay(choiceContext, selectedCard, null);
            }
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars.HpLoss.UpgradeValueBy(-1m); // 升级后仅失去1点生命
        }
    }
}
