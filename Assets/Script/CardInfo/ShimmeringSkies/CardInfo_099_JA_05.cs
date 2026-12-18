using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_099_JA_05 : CardInfo
{
    public CardInfo_099_JA_05()
    {
        this.cardNo = "099_JA_05";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "漠然の宝球";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.StefanoZanchi;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【エメラルドの顔料】２(インク)，このアイテムを退場させる ： あなたのキャラクター全員はあなたの次のターンの始めまで、魔除を得る。（対戦相手はチャレンジ以外で魔除を持つあなたのキャラクターを選べない。）";
    }
}
