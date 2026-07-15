using System.Threading.Tasks;
using hoshino_armed.src.Card;
using hoshino_armed.src.Power;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace hoshino_armed.src.Relic.relics
{
    /// <summary>
    /// 折翼蝴蝶：初始遗物的先古升级版本
    /// 每当你触发一张反击牌，你的下一张攻击牌造成的伤害提高25%（可叠加）。
    /// </summary>
    public sealed class BrokenWingButterfly : RelicModel, ICounterRelic
    {
        public override RelicRarity Rarity => RelicRarity.Ancient;

        public async Task OnCounterTriggered(PlayerChoiceContext? cc, HoshinoCardModel.CounterTrigger trigger, HoshinoCardModel card)
        {
            Flash();
            await PowerCmd.Apply<ButterflyDamageUpPower>(base.Owner.Creature, 1m, base.Owner.Creature, null);
        }
    }
}
