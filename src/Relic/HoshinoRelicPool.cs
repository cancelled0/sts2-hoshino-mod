using System.Collections.Generic;
using Godot;
using hoshino_armed.src.Relic.relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace hoshino_armed.src.Relic
{
    public sealed class HoshinoRelicPool : RelicPoolModel
    {
        public override string EnergyColorName => "hoshino";

        public override Color LabOutlineColor => new Color("C546EC");

        protected override IEnumerable<RelicModel> GenerateAllRelics()
        {
            return new RelicModel[]
            {
                ModelDb.Relic<SupportDrone>(),
                ModelDb.Relic<GoldenShrimp>(),
                ModelDb.Relic<InflatableWhale>()
            };
        }
    }
}
