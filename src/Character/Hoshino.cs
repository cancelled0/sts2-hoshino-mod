using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Godot;
using hoshino_armed.src.Card.cards.basic;
using hoshino_armed.src.Potion;
using hoshino_armed.src.Relic;
using hoshino_armed.src.Relic.mechanics;
using hoshino_armed.src.Relic.relics;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace hoshino_armed;

public sealed class Hoshino : CharacterModel
{
    public const string energyColorName = "hoshino";

    public override CharacterGender Gender => CharacterGender.Feminine;

    protected override CharacterModel? UnlocksAfterRunAs => null;

    public override Color NameColor => new Color("C546EC");

    public override int StartingHp => 85;

    public override int StartingGold => 99;

    public override CardPoolModel CardPool => ModelDb.CardPool<HoshinoCardPool>();

    public override PotionPoolModel PotionPool => ModelDb.PotionPool<HoshinoPotionPool>();

    public override RelicPoolModel RelicPool => ModelDb.RelicPool<HoshinoRelicPool>();

    public override IEnumerable<CardModel> StartingDeck => new CardModel[10]
    {
        ModelDb.Card<StrikeHoshino>(),
        ModelDb.Card<StrikeHoshino>(),
        ModelDb.Card<StrikeHoshino>(),
        ModelDb.Card<StrikeHoshino>(),
        ModelDb.Card<DefendHoshino>(),
        ModelDb.Card<DefendHoshino>(),
        ModelDb.Card<DefendHoshino>(),
        ModelDb.Card<DefendHoshino>(),
        ModelDb.Card<FightBack>(),
        ModelDb.Card<ReactiveArmour>(),
    };

    public override IReadOnlyList<RelicModel> StartingRelics => new RelicModel[]
    {
        ModelDb.Relic<BerettaM92F>(),
        ModelDb.Relic<HoshinoStanceManager>()
    };

    public override float AttackAnimDelay => 0.15f;

    public override float CastAnimDelay => 0.25f;

    public override Color EnergyLabelOutlineColor => new Color("785490FF");

    public override List<string> GetArchitectAttackVfx()
    {
        int num = 5;
        List<string> list = new List<string>(num);
        CollectionsMarshal.SetCount(list, num);
        Span<string> span = CollectionsMarshal.AsSpan(list);
        int i = 0;
        span[i] = "vfx/vfx_attack_slash";
        i++;
        span[i] = "vfx/vfx_heavy_blunt";
        i++;
        span[i] = "vfx/vfx_attack_blunt";
        i++;
        span[i] = "vfx/vfx_bloody_impact";
        i++;
        span[i] = "vfx/vfx_rock_shatter";
        return list;
    }
}
