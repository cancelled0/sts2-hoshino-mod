using System.Threading.Tasks;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using hoshino_armed.src.Card;

namespace hoshino_armed.src.Power
{
    public interface IHoshinoCounterPower
    {
        /// <summary>
        /// 反击触发【前】调用。用于修改卡牌状态（如 ComboPower 增加重放次数）。
        /// 默认空实现，不强制所有实现类重写。
        /// </summary>
        void BeforeCounterTrigger(HoshinoCardModel card, HoshinoCardModel.CounterTrigger trigger) { }

        Task OnCounterTriggered(PlayerChoiceContext? cc, HoshinoCardModel.CounterTrigger trigger);
    }
}
