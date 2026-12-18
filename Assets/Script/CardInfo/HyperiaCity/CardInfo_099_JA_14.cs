using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_099_JA_14 : CardInfo
{
    public CardInfo_099_JA_14()
    {
        this.cardNo = "099_JA_14";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "化学反応";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.ClioSchaffner;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.BigHero6;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "カードを１枚引く。あなたのアイテム１つを選び、退場させてもよい。そうしたなら、対戦相手１人を選び、そのプレイヤーはカードを１枚選んで捨てる。";
    }
}
