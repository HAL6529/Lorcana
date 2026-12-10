using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_197_JA_06 : CardInfo
{
    public CardInfo_197_JA_06()
    {
        this.cardNo = "197_JA_06";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "双子の射撃";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.Taraneh;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.PeterPan;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "キャラクター１体を選び、２ダメージを与える。その後、カードを１枚選んで捨てることで他のキャラクター１体を選び、２ダメージを与えてもよい。";
    }
}
