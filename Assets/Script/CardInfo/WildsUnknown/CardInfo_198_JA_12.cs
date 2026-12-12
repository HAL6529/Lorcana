using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_198_JA_12 : CardInfo
{
    public CardInfo_198_JA_12()
    {
        this.cardNo = "198_JA_12";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "カード・アドバンテージ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.IsaiahMesq;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.AliceInWonderland;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "このターンに対戦相手のキャラクターがチャレンジ中に退場していたなら、カードを２枚引く。";
    }
}
