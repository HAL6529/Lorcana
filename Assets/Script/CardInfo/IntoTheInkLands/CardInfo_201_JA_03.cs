using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_201_JA_03 : CardInfo
{
    public CardInfo_201_JA_03()
    {
        this.cardNo = "201_JA_03";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "トレジャー・プラネットへの地図";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GabrielAngelo;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.TreasurePlanet;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【ゲートの鍵】(エグザード)： このターン、あなたが次にロケーションをプレイするコストの支払いは１(インク)減る。\r\n 【道を示す】あなたがあなたのキャラクターをロケーションに移動させるコストの支払いは１(インク)減る。";
    }
}
