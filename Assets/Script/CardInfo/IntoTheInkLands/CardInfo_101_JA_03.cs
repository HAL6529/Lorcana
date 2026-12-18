using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_101_JA_03 : CardInfo
{
    public CardInfo_101_JA_03()
    {
        this.cardNo = "101_JA_03";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ファング";
        this.cardName2 = "川の都市";
        this.power = 2;
        this.toughness = 6;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.MichaelGuimont;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.RayaAndTheLastDragon;
        this.type = EnumController.Type.Location;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【水に囲まれた街】 ここにいるキャラクターは魔除と回避を得る。（対戦相手はチャレンジ以外で魔除を持つあなたのキャラクターを選べない。回避を持つキャラクターには回避を持つキャラクターだけがチャレンジできる。）";
    }
}
