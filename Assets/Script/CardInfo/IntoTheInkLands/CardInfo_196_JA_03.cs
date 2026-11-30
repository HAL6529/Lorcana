using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_196_JA_03 : CardInfo
{
    public CardInfo_196_JA_03()
    {
        this.cardNo = "196_JA_03";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ドッカーン！";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.HeidiNeunhoffer;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.TreasurePlanet;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "キャラクター１体かロケーション１つを選び、２ダメージを与える。";
    }
}
