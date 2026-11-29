using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_100_JA_01 : CardInfo
{
    public CardInfo_100_JA_01()
    {
        this.cardNo = "100_JA_01";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "凶悪な裏切り";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MichaelaMartin;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "キャラクター１体を選び、このターン、+２(攻撃力)する。ヴィランズ・キャラクターが選ばれたなら、代わりに+３(攻撃力)する。";
    }
}
