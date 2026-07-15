using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using hoshino_armed.src.Power;

namespace hoshino_armed.src.Card
{
    /// <summary>
    /// 反击遗物接口。实现此接口的遗物会在任意反击牌触发时收到通知。
    /// </summary>
    public interface ICounterRelic
    {
        Task OnCounterTriggered(PlayerChoiceContext? cc, HoshinoCardModel.CounterTrigger trigger, HoshinoCardModel card);
    }

    /// <summary>
    /// Hoshino 角色卡牌基类。继承 CardModel，提供反击牌三种触发条件、统一反击逻辑、回合结束效果等通用功能。
    /// </summary>
    public abstract class HoshinoCardModel : CardModel
    {
        // ==================== 反击牌系统 ====================

        /// <summary>防止同一张牌在单次触发链中重入（无限循环防护）。</summary>
        private bool _isCounterTriggering;

        /// <summary>
        /// 反击触发条件类型。
        /// </summary>
        public enum CounterTrigger
        {
            /// <summary>受到伤害时触发（默认）</summary>
            OnDamaged,
            /// <summary>失去生命时触发</summary>
            OnHpLost,
            /// <summary>打出符合条件的牌时触发</summary>
            OnCardPlayed
        }

        /// <summary>
        /// 是否为反击牌。反击牌在手牌中时，满足 <see cref="Trigger"/> 条件会自动触发对应效果并弃置自身。
        /// </summary>
        public virtual bool IsCounterCard => false;

        /// <summary>
        /// 反击触发条件。默认 <see cref="CounterTrigger.OnDamaged"/>。
        /// </summary>
        public virtual CounterTrigger Trigger => CounterTrigger.OnDamaged;

        // === 公共 ===

        /// <summary>
        /// 反击专属重放加成（仅影响反击触发，不影响 OnPlay）。由 <see cref="AddCounterRepeatBonus"/> 累加。
        /// </summary>
        private int _counterRepeatBonus;

        /// <summary>
        /// 反击后卡牌去向。默认 <see cref="PileType.Discard"/>（弃置）。
        /// 可重写为 <see cref="PileType.Hand"/>（回手，下次可再次触发）或 <see cref="PileType.Exhaust"/>（消耗）。
        /// </summary>
        protected virtual PileType CounterResultPile => PileType.Discard;

        /// <summary>
        /// 反击专属重放加成（只读）。仅供 ComboPower 等反击专属效果修改。
        /// </summary>
        public int CounterRepeatBonus => _counterRepeatBonus;

        /// <summary>
        /// 反击效果实际重复执行次数。
        /// = 1 + BaseReplayCount（游戏本体重放，流入反击） + CounterRepeatBonus（反击专属加成，不流入 OnPlay）。
        /// </summary>
        public int CounterRepeatCount => 1 + BaseReplayCount + _counterRepeatBonus;

        /// <summary>
        /// 增量增加反击专属重放次数。
        /// </summary>
        public void AddCounterRepeatBonus(int delta) => _counterRepeatBonus += delta;

        /// <summary>
        /// 当任意反击牌触发后，手牌中所有 HoshinoCardModel 会收到此通知。
        /// 重写以在反击时获得增益（如加力量、加格挡等）。cc 在 OnHpLost 路径下为 null。
        /// </summary>
        protected virtual Task OnCounterTriggered(PlayerChoiceContext? cc, CounterTrigger trigger)
        {
            return Task.CompletedTask;
        }

        private void ApplyPreTriggerPowerBonuses(CounterTrigger trigger)
        {
            var powers = Owner?.Creature?.Powers;
            if (powers == null) return;
            foreach (var power in powers)
            {
                if (power is IHoshinoCounterPower counterPower)
                    counterPower.BeforeCounterTrigger(this, trigger);
            }
        }

        private async Task BroadcastCounterTrigger(PlayerChoiceContext? cc, CounterTrigger trigger)
        {
            var handPile = Owner?.Piles.FirstOrDefault(p => p.Type == PileType.Hand);
            if (handPile == null) return;

            foreach (var card in handPile.Cards.OfType<HoshinoCardModel>())
            {
                if (card == this) continue;
                await card.OnCounterTriggered(cc, trigger);
            }

            var powers = Owner?.Creature?.Powers;
            if (powers != null)
            {
                foreach (var power in powers)
                {
                    if (power is IHoshinoCounterPower counterPower)
                        await counterPower.OnCounterTriggered(cc, trigger);
                }
            }

            var relics = Owner?.Relics;
            if (relics != null)
            {
                foreach (var relic in relics.OfType<ICounterRelic>())
                {
                    await relic.OnCounterTriggered(cc, trigger, this);
                }
            }
        }

        // === 触发条件 1: 受到伤害时 ===

        /// <summary>
        /// 受到伤害时触发（伤害结算前）。对标荆棘的威慑机制——反伤可取消本次攻击。
        /// dealer 为伤害来源，保证非空且非自身。
        /// </summary>
        protected virtual Task OnCounterDamaged(PlayerChoiceContext cc, Creature dealer)
        {
            return Task.CompletedTask;
        }

        private bool CanTriggerCounter()
        {
            if (Owner?.Creature == null)
                return false;
            return !Owner.Creature.HasPower<DefenseFormPower>();
        }

        public override async Task BeforeDamageReceived(
            PlayerChoiceContext choiceContext,
            Creature target,
            decimal amount,
            ValueProp props,
            Creature? dealer,
            CardModel? cardSource)
        {
            if (!IsCounterCard || Trigger != CounterTrigger.OnDamaged) return;
            if (!IsInHand()) return;
            if (target != Owner.Creature) return;
            if (dealer == null || dealer == Owner.Creature) return;
            if (_isCounterTriggering) return;
            if (!CanTriggerCounter()) return;

            ApplyPreTriggerPowerBonuses(CounterTrigger.OnDamaged);
            _isCounterTriggering = true;
            int repeat = CounterRepeatCount;
            for (int r = 0; r < repeat; r++)
            {
                await OnCounterDamaged(choiceContext, dealer);
            }
            _counterRepeatBonus = 0;
            await BroadcastCounterTrigger(choiceContext, CounterTrigger.OnDamaged);
            await MoveToCounterResultPile(choiceContext);
            _isCounterTriggering = false;
        }

        // === 触发条件 2: 失去生命时 ===

        /// <summary>
        /// 失去生命时触发。delta 为血量变化量（负数为失去生命）。无 PlayerChoiceContext，适合增益/减益类效果。
        /// </summary>
        protected virtual Task OnCounterHpLost(decimal delta)
        {
            return Task.CompletedTask;
        }

        public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
        {
            if (!IsCounterCard || Trigger != CounterTrigger.OnHpLost) return;
            if (delta >= 0) return;
            if (!IsInHand()) return;
            if (creature != Owner.Creature) return;
            if (_isCounterTriggering) return;
            if (!CanTriggerCounter()) return;

            ApplyPreTriggerPowerBonuses(CounterTrigger.OnHpLost);
            _isCounterTriggering = true;
            int repeat = CounterRepeatCount;
            for (int r = 0; r < repeat; r++)
            {
                await OnCounterHpLost(delta);
            }
            _counterRepeatBonus = 0;
            await BroadcastCounterTrigger(null, CounterTrigger.OnHpLost);
            await MoveToCounterResultPile();
            _isCounterTriggering = false;
        }

        // === 触发条件 3: 打出符合条件的牌时 ===

        /// <summary>
        /// 判断打出的牌是否符合反击条件。子类重写以实现过滤逻辑。
        /// </summary>
        protected virtual bool ShouldTriggerOnCardPlayed(CardPlay cardPlay)
        {
            return false;
        }

        /// <summary>
        /// 打出符合条件的牌时触发。cardPlay 包含被打出的卡牌信息。
        /// </summary>
        protected virtual Task OnCounterCardPlayed(PlayerChoiceContext cc, CardPlay cardPlay)
        {
            return Task.CompletedTask;
        }

        public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
        {
            if (!IsCounterCard || Trigger != CounterTrigger.OnCardPlayed) return;
            if (!IsInHand()) return;
            if (!ShouldTriggerOnCardPlayed(cardPlay)) return;
            if (_isCounterTriggering) return;
            if (!CanTriggerCounter()) return;

            ApplyPreTriggerPowerBonuses(CounterTrigger.OnCardPlayed);
            _isCounterTriggering = true;
            int repeat = CounterRepeatCount;
            for (int r = 0; r < repeat; r++)
            {
                await OnCounterCardPlayed(context, cardPlay);
            }
            _counterRepeatBonus = 0;
            await BroadcastCounterTrigger(context, CounterTrigger.OnCardPlayed);
            await MoveToCounterResultPile(context);
            _isCounterTriggering = false;
        }


        // === 公共工具 ===

        private bool IsInHand()
        {
            return Pile?.Type == PileType.Hand;
        }

        private async Task MoveToCounterResultPile(PlayerChoiceContext cc)
        {
            if (CounterResultPile == PileType.Exhaust)
                await CardCmd.Exhaust(cc, this);
            else if (CounterResultPile == PileType.Hand)
                await CardPileCmd.Add(this, PileType.Hand);
            else
                await CardCmd.Discard(cc, this);
        }

        /// <summary>
        /// 无 PlayerChoiceContext 版本（<see cref="OnCounterHpLost"/> 路径使用）。
        /// </summary>
        private async Task MoveToCounterResultPile()
        {
            if (CounterResultPile == PileType.Exhaust)
                await CardPileCmd.Add(this, PileType.Exhaust);
            else if (CounterResultPile == PileType.Hand)
                await CardPileCmd.Add(this, PileType.Hand);
            else
                await CardPileCmd.Add(this, PileType.Discard);
        }


        protected HoshinoCardModel(int canonicalEnergyCost, CardType type, CardRarity rarity, TargetType targetType, bool shouldShowInCardLibrary = true)
            : base(canonicalEnergyCost, type, rarity, targetType, shouldShowInCardLibrary)
        {
        }
    }
}
