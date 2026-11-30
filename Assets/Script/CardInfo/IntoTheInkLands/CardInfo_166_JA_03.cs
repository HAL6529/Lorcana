using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_166_JA_03 : CardInfo
{
    public CardInfo_166_JA_03()
    {
        this.cardNo = "166_JA_03";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "スクルージのシルクハット";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GabrielAngelo;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.DuckTales;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【商売上手】(エグザード)： このターン、あなたが次にアイテムをプレイするコストの支払いは１(インク)減る。";
    }
}
