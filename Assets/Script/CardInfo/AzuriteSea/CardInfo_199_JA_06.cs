using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_199_JA_06 : CardInfo
{
    public CardInfo_199_JA_06()
    {
        this.cardNo = "199_JA_06";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "この世は不公平なものだ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MarianaMoreno;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "各対戦相手は自分のキャラクター１体を選び、４ダメージを与える。";
    }
}
