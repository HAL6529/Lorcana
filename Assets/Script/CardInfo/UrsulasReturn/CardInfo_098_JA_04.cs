using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_098_JA_04 : CardInfo
{
    public CardInfo_098_JA_04()
    {
        this.cardNo = "098_JA_04";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "隠されしインクキャスター";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AdamFenton;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【真新しいインク】このアイテムをプレイしたとき、カードを１枚引く。\r\n 【想像以上の宝物】あなたの手札にあるカードは(カラー)を持つものとして扱う。";
    }
}
