using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_121_JA_04 : CardInfo
{
    public CardInfo_121_JA_04()
    {
        this.cardNo = "121_JA_04";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "ラーヤ";
        this.cardName2 = "勇猛なる守り手";
        this.power = 3;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.PeterBrockhammer;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.RayaAndTheLastDragon;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【私を怒らせないで】このキャラクターが他のキャラクター１体にチャレンジするたび、あなたの場の、ダメージを受けている他のキャラクターと同じ数のロアを得る。";
    }
}
