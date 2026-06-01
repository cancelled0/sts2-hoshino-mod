using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace hoshino_armed
{
    [ModInitializer(nameof(Initialize))]
    public static class ModInitializer
    {
        public static void Initialize()
        {
            var harmony = new Harmony("hoshino_armed");
            harmony.PatchAll();
            Log.Info("hoshino_armed - 初始化完成");
        }
    }
}
