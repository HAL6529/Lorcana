using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_064_JA_05 : CardInfo
{
    public CardInfo_064_JA_05()
    {
        this.cardNo = "064_JA_05";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "懐古の宝球";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.StefanoZanchi;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【アメジストの顔料】２(インク)，このアイテムを退場させる ： コスト３以下の、キャラクター１体、アイテム１つまたはロケーション１つを選び、それのプレイヤーの手札に戻す。";
    }
}
