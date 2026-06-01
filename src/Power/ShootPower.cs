using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using ShootCard = hoshino_armed.src.Card.cards.common.Shoot;

namespace hoshino_armed.src.Power
{
    //拔枪射击卡牌使用的，临时减少力量能力debuff
    public sealed class ShootPower : TemporaryStrengthPower
    {
        public override AbstractModel OriginModel => ModelDb.Card<ShootCard>();
        protected override bool IsPositive => false;
    }
}
