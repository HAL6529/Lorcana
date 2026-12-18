using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_159_JA_03 : CardInfo
{
    public CardInfo_159_JA_03()
    {
        this.cardNo = "159_JA_03";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "注意そらし";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GiuseppeDiMaio;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "キャラクター１体を選び、このターン、-２(攻撃力)する。カードを１枚引く。";
    }
}
