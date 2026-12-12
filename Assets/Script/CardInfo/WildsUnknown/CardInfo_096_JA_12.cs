using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_096_JA_12 : CardInfo
{
    public CardInfo_096_JA_12()
    {
        this.cardNo = "096_JA_12";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "破壊工作";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.WouterBruneel;
        this.classList = new List<EnumController.Class> ();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.AtlantisTheLostEmpire;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "アイテム１つかロケーション１つを選び、それと、同じ名前の他のすべてのアイテムとロケーションを退場させる。";
    }
}
