using HarmonyLib;
using hoshino_armed.src.Relic.relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace hoshino_armed.src.Patches
{
    /// <summary>
    /// 让欧洛巴斯之触能把伯莱塔M92F升级成折翼蝴蝶。
    /// </summary>
    [HarmonyPatch(typeof(TouchOfOrobas), nameof(TouchOfOrobas.GetUpgradedStarterRelic))]
    public static class TouchOfOrobasGetUpgradedStarterRelicPatch
    {
        static void Postfix(RelicModel starterRelic, ref RelicModel __result)
        {
            if (starterRelic is BerettaM92F)
            {
                __result = ModelDb.Relic<BrokenWingButterfly>().ToMutable();
            }
        }
    }
}
