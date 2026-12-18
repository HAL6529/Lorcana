using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_031_JA_01 : CardInfo
{
    public CardInfo_031_JA_01()
    {
        this.cardNo = "031_JA_01";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "私を忘れたのか";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AlicePisoni;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "各対戦相手はカードを２枚選んで捨てる。";
    }
}
