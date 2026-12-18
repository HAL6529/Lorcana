using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_031_JA_04 : CardInfo
{
    public CardInfo_031_JA_04()
    {
        this.cardNo = "031_JA_04";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "奇跡のロウソク";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.KuyaJaypi;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【おばあちゃんのギフト】このアイテムを退場させる ： あなたの場にキャラクターが３体以上いるなら、ロアを２つ得て、ロケーション１つを選び、２ダメージまで取り除く。";
    }
}
