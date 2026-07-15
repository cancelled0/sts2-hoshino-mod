using HarmonyLib;
using hoshino_armed;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.AllCardPools), MethodType.Getter)]
public static class ModelDbAllCardPoolsPatch
{
    static void Postfix(ref IEnumerable<CardPoolModel> __result)
    {
        __result = __result.Append(ModelDb.CardPool<HoshinoCardPool>()).Distinct();
    }
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.AllCharacters), MethodType.Getter)]
public static class ModelDbAllCharactersPatch
{
    static void Postfix(ref IEnumerable<CharacterModel> __result)
    {
        __result = __result.Append(ModelDb.Character<Hoshino>()).Distinct();
    }
}
