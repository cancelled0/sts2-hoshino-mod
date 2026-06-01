using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using AfterActsCard = hoshino_armed.src.Card.cards.uncommon.AfterActs;

namespace hoshino_armed.src.Power
{
    //临时力量
    //用于AfterActs的临时力量效果
    public sealed class AfterActsTempPower : TemporaryStrengthPower
    {
        public override AbstractModel OriginModel => ModelDb.Card<AfterActsCard>();
    }
}
