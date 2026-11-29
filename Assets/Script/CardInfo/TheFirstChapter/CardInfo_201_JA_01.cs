using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_201_JA_01 : CardInfo
{
    public CardInfo_201_JA_01()
    {
        this.cardNo = "201_JA_01";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "野獣の鏡";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.SamantaErdini;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.BeautyAndTheBeast;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【見せろ！】(エグザード)，３(インク)：あなたの手札が０枚なら、カードを１枚引く。";
    }
}
