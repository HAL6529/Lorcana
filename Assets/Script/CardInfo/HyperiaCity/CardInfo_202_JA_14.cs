using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_202_JA_14 : CardInfo
{
    public CardInfo_202_JA_14()
    {
        this.cardNo = "202_JA_14";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "空の海賊の飛行機";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.LucaPinelli;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.TaleSpin;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【避けてみな！】このアイテムをプレイしたとき、キャラクター１体を選び、１ダメージを与えてもよい。\r\n 【バレルロール】(エグザード)，１(インク)：キャラクター１体を選び、そのキャラクターはこのターン、警戒を得る。（警戒を持つキャラクターは回避を持つかのようにチャレンジできる。）";
    }
}
