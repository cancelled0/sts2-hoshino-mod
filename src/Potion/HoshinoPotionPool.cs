using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Models;

namespace hoshino_armed.src.Potion;

public sealed class HoshinoPotionPool : PotionPoolModel
{
    public override string EnergyColorName => "hoshino";

    public override Color LabOutlineColor => new Color("C546EC");

    protected override IEnumerable<PotionModel> GenerateAllPotions()
    {
        return System.Array.Empty<PotionModel>();
    }
}
