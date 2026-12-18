using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_201_JA_14 : CardInfo
{
    public CardInfo_201_JA_14()
    {
        this.cardNo = "201_JA_14";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "ハイペリアシティ急行";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.CrosbyGuerrero;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【通勤快適】(エグザード)：あなたのキャラクター１体をコストを支払わずにロケーション１つに移動させる。\r\n 【スタイリッシュで便利】あなたのハイペリアシティ・ロケーションは +２(意志力)される。";
    }
}
