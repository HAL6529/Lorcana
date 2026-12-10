using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_165_JA_06 : CardInfo
{
    public CardInfo_165_JA_06()
    {
        this.cardNo = "165_JA_06";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "ロボットを準備しな";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.IanMacDonald;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.BigHero6;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "以下から１つを選ぶ。\r\n ・アイテム１つを選び、レディする。\r\n ・ロボット・キャラクター１体を選び、レディする。そのキャラクターはこのターン、クエストできない。";
    }
}
