using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_133_JA_06 : CardInfo
{
    public CardInfo_133_JA_06()
    {
        this.cardNo = "133_JA_06";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "ゴールドコイン";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GabrielAngelo;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.WreckItRalph;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【キラキラアクセス】(エグザード)，１(インク)，このアイテムを退場させる：あなたのキャラクター１体を選び、レディする。そのキャラクターはこのターン、クエストできない。";
    }
}
