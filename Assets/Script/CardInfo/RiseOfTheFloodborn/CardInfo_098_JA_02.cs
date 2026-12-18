using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_098_JA_02 : CardInfo
{
    public CardInfo_098_JA_02()
    {
        this.cardNo = "098_JA_02";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "催眠術";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.LaurenLevering;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.TheJungleBook;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "各対戦相手はカードを１枚選んで捨てる。カードを１枚引く。";
    }
}
