using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_165_JA_03 : CardInfo
{
    public CardInfo_165_JA_03()
    {
        this.cardNo = "165_JA_03";
        this.inkCost = 7;
        this.availableInk = false;
        this.cardName1 = "ラッキーダイム";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.LeonardoGiammichele;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.DuckTales;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "【わしの宝物】(エグザード)，２(インク)： あなたのキャラクター１体を選び、そのキャラクターの(ロア値)と同じ数のロアを得る。";
    }
}
