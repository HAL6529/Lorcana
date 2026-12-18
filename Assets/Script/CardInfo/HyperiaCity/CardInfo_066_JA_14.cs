using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_066_JA_14 : CardInfo
{
    public CardInfo_066_JA_14()
    {
        this.cardNo = "066_JA_14";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "マーリンの杖";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.RudyHillAndMikeParker;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.TheSwordInTheStone;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【魔法の後押し】(エグザード)，あなたの手札から同じ名前のカードを２枚公開する ： このターン、あなたが次にその名前のカードをプレイするコストの支払いは１(インク)減る。";
    }
}
