using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_096_JA_01 : CardInfo
{
    public CardInfo_096_JA_01()
    {
        this.cardNo = "096_JA_01";
        this.inkCost = 1;
        this.availableInk = false;
        this.cardName1 = "暴走";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MattChapman;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "ダメージを受けているキャラクター１体を選び、２ダメージを与える。";
    }
}
