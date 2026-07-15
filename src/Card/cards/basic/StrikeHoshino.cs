using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using hoshino_armed.src.Card;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace hoshino_armed.src.Card.cards.basic;

public sealed class StrikeHoshino : HoshinoCardModel
{
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Strike };

    //造成6点伤害、
    protected override List<DynamicVar> CanonicalVars => [
        new DamageVar(6m, ValueProp.Move)];

    public StrikeHoshino() :
        base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    { 
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
         .FromCard(this) // 攻击来源
         .Targeting(cardPlay.Target) // 攻击目标
         .WithHitFx("vfx/vfx_attack_slash") // 攻击特效
         .Execute(choiceContext); // 执行攻击效果
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m); // 升级后加 3 点伤害
    }
}

