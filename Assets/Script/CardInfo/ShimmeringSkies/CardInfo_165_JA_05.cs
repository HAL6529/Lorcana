using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_165_JA_05 : CardInfo
{
    public CardInfo_165_JA_05()
    {
        this.cardNo = "165_JA_05";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ヒーローのメダル";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.ToniBruno;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.WreckItRalph;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【おめでとう、よくやった】(エグザード)，２(インク)，このアイテムを退場させる ： あなたのキャラクター１体を選び、このターン、+２(ロア値)する。";
    }
}
