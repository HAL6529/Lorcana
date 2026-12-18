using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_219_JA_04 : CardInfo
{
    public CardInfo_219_JA_04()
    {
        this.cardNo = "219_JA_04";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "アリエルの岩屋";
        this.cardName2 = "秘密の場所";
        this.power = 2;
        this.toughness = 7;
        this.lore = 0;
        this.illustrator = EnumController.Illustrator.JeremyAdams;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.TheLittleMermaid;
        this.type = EnumController.Type.Location;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【掘り出し物の宝物】あなたの場にアイテムが３つ以上ある間、このロケーションは+２(ロア値)される。";
    }
}
