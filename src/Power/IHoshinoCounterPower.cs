using System.Threading.Tasks;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using hoshino_armed.src.Card;

namespace hoshino_armed.src.Power
{
    public interface IHoshinoCounterPower
    {
        Task OnCounterTriggered(PlayerChoiceContext? cc, HoshinoCardModel.CounterTrigger trigger);
    }
}
