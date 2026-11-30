using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_131_JA_03 : CardInfo
{
    public CardInfo_131_JA_03()
    {
        this.cardNo = "131_JA_03";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "海渡り";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AlexShin;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "あなたのキャラクターを２体までコストを支払わずに同じロケーションに移動する。";
    }
}
