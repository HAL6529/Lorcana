using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_093_JA_04 : CardInfo
{
    public CardInfo_093_JA_04()
    {
        this.cardNo = "093_JA_04";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ひらり！";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.WouterBruneel;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、魔除と回避を得る。（対戦相手はチャレンジ以外で魔除を持つあなたのキャラクターを選べない。回避を持つキャラクターには回避を持つキャラクターだけがチャレンジできる。）";
    }
}
