using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_132_JA_14 : CardInfo
{
    public CardInfo_132_JA_14()
    {
        this.cardNo = "132_JA_14";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "リヴェラ家の写真";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AndyEstradaAndGregShrader;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.Coco;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【過去への敬意】(エグザード)，１(インク)： 以下から１つを選ぶ。\r\n • あなたのデッキの上からカードを２枚捨て札に置く。\r\n • あなたの捨て札にカードが１０枚以上あるなら、ロアを１つ得る。";
    }
}
