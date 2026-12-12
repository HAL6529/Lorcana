using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_196_JA_10 : CardInfo
{
    public CardInfo_196_JA_10()
    {
        this.cardNo = "196_JA_10";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "点と線とをつなげ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.KevinSidharta;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.Zootopia;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "対戦相手のキャラクター１体を選び、そのキャラクターはそれのプレイヤーの次のターンの間、チャレンジできない。カードを１枚引く。";
    }
}
