using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_027_JA_04 : CardInfo
{
    public CardInfo_027_JA_04()
    {
        this.cardNo = "027_JA_04";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "応急手当";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GonzaloKenny;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "あなたの各キャラクターからそれぞれ１ダメージまで取り除く。";
    }
}
