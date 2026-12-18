using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_030_JA_04 : CardInfo
{
    public CardInfo_030_JA_04()
    {
        this.cardNo = "030_JA_04";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "さあさあサインして！";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MarianaMoreno;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.TheLittleMermaid;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "各対戦相手はカードを１枚選んで捨ててもよい。そうしなかった対戦相手１人につき２つのロアを得る。";
    }
}
