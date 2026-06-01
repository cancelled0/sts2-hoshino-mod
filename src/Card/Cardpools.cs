using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using Godot;


//注册一个名称为HoshinoCardpool的角色卡池

public sealed class HoshinoCardPool : CardPoolModel
{
    public override string Title => "Hoshino";
    public override string EnergyColorName => "Hoshino";
    public override string CardFrameMaterialPath => "card_frame_hoshino_pink";
    public override Color DeckEntryCardColor => new Color("#C546EC");
    public override Color EnergyOutlineColor => new Color("785490");
    public override bool IsColorless => false;

    protected override CardModel[] GenerateAllCards()
    {
        return new CardModel[]
        {
            //写入定义的卡牌实例
        };
    }
}