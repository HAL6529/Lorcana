using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_134_JA_04 : CardInfo
{
    public CardInfo_134_JA_04()
    {
        this.cardNo = "134_JA_04";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "生命の宝球";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.SandaraTang;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【ルビーの顔料】１(インク)，このアイテムを退場させる ： キャラクター１体を選び、そのキャラクターはこのターン、突進を得て、+２(攻撃力)される。（突進を持つキャラクターはプレイされたターンにチャレンジできる。）";
    }
}
