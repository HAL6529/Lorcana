using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_031_JA_06 : CardInfo
{
    public CardInfo_031_JA_06()
    {
        this.cardNo = "031_JA_06";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "ナヴィーンのウクレレ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.LeviRogers;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.ThePrincessAndTheFrog;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【一曲弾こうか！】１(インク)，このアイテムを退場させる：キャラクター１体を選び、そのキャラクターはこのターン、歌を歌う際にコストが+３されているものとして扱う。";
    }
}
