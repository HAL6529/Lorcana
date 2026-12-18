using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_102_JA_06 : CardInfo
{
    public CardInfo_102_JA_06()
    {
        this.cardNo = "102_JA_06";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "フクロウ島";
        this.cardName2 = "秘められた入り口";
        this.power = 1;
        this.toughness = 6;
        this.lore = 0;
        this.illustrator = EnumController.Illustrator.AlexAccorsi;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Location;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【チームワーク】各ターン、あなたが１枚目のアクションをプレイするコストの支払いはここにいるあなたのキャラクターと同じ数だけ１(インク)減る。\r\n 【学びの楽園】各ターン、あなたが２枚目のアクションをプレイするたび、ロアを３つ得る。";
    }
}
