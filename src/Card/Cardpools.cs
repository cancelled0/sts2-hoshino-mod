using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using Godot;
using hoshino_armed.src.Card.cards;
using hoshino_armed.src.Card.cards.basic;
using hoshino_armed.src.Card.cards.common;
using hoshino_armed.src.Card.cards.uncommon;
using hoshino_armed.src.Card.cards.rare;
using hoshino_armed.src.Card.cards.ancient;
using hoshino_armed.src.Card.cards.statues;

public sealed class HoshinoCardPool : CardPoolModel
{
    public override string Title => "Hoshino";
    public override string EnergyColorName => "Hoshino";
    public override string CardFrameMaterialPath => "card_frame_hoshino_pink";
    public override Color DeckEntryCardColor => new Color("C546EC");
    public override Color EnergyOutlineColor => new Color("785490");
    public override bool IsColorless => false;

    protected override CardModel[] GenerateAllCards()
    {
        return new CardModel[]
        {
            // Basic (4张)
            ModelDb.Card<StrikeHoshino>(),
            ModelDb.Card<DefendHoshino>(),
            ModelDb.Card<FightBack>(),
            ModelDb.Card<ReactiveArmour>(),
            // Common (15张)
            ModelDb.Card<BioShoot>(),
            ModelDb.Card<Shoot>(),
            ModelDb.Card<Shield>(),
            ModelDb.Card<HitTheGround>(),
            ModelDb.Card<CutOffThePast>(),
            ModelDb.Card<FireBottle>(),
            ModelDb.Card<FlashBang>(),
            ModelDb.Card<BreakThrough>(),
            ModelDb.Card<BreakArmor>(),
            ModelDb.Card<Finding>(),
            ModelDb.Card<HeavyKick>(),
            ModelDb.Card<ManbaStrike>(),
            ModelDb.Card<Raid>(),
            ModelDb.Card<Squat>(),
            ModelDb.Card<HoldPosition>(),
            ModelDb.Card<TrackShoot>(),
            // Uncommon (13张)
            ModelDb.Card<AfterActs>(),
            ModelDb.Card<Aim>(),
            ModelDb.Card<FightToDeath>(),
            ModelDb.Card<FollowUp>(),
            ModelDb.Card<LeapForward>(),
            ModelDb.Card<Combo>(),
            ModelDb.Card<Memorize>(),
            ModelDb.Card<MetalStorm>(),
            ModelDb.Card<Mocking>(),
            ModelDb.Card<MoreMore>(),
            ModelDb.Card<Overwhelming>(),
            ModelDb.Card<hoshino_armed.src.Card.cards.uncommon.Reflect>(),
            ModelDb.Card<Sharpen>(),
            ModelDb.Card<ShotgunStrike>(),
            ModelDb.Card<TakeOff>(),
            // Rare (7张)
            ModelDb.Card<Hemostatic>(),
            ModelDb.Card<Horrible>(),
            ModelDb.Card<Organize>(),
            ModelDb.Card<PayDay>(),
            ModelDb.Card<Reshape>(),
            ModelDb.Card<Solemnity>(),
            ModelDb.Card<SpecialAttack>(),
            ModelDb.Card<Suppression>(),
            // Ancient (2张)
            ModelDb.Card<EyeOfHorus>(),
            ModelDb.Card<Revenge>(),
            // Token (1张)
            ModelDb.Card<TheThirdHand>(),
            // Status (1张)
            ModelDb.Card<Shadows>(),
        };
    }
}
