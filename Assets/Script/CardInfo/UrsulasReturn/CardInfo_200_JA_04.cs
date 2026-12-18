using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_200_JA_04 : CardInfo
{
    public CardInfo_200_JA_04()
    {
        this.cardNo = "200_JA_04";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "剛健の宝球";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MarianaMoreno;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【源力】このアイテムをプレイしたとき、カードを１枚引いてもよい。【スティールの顔料】１(インク)，このアイテムを退場させる ： あなたのキャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、護衛を得る。（あなたのキャラクターにチャレンジする対戦相手のキャラクターは、可能なら護衛を持つキャラクターを選ぶ。）";
    }
}
