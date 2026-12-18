using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_029_JA_03 : CardInfo
{
    public CardInfo_029_JA_03()
    {
        this.cardNo = "029_JA_03";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "浄化の雨水";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.Cookie;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.RayaAndTheLastDragon;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【古代の力】このアイテムを退場させる ： あなたの各キャラクターからそれぞれ２ダメージまで取り除く。";
    }
}
