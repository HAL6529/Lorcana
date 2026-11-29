using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_099_JA_02 : CardInfo
{
    public CardInfo_099_JA_02()
    {
        this.cardNo = "099_JA_02";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "即興の護身";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.ManeKandalyanManderson;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "キャラクター１体を選び、このターン、+１(攻撃力)する。カードを１枚引く。";
    }
}
