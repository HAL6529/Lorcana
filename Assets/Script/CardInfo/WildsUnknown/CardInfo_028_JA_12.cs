using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_028_JA_12 : CardInfo
{
    public CardInfo_028_JA_12()
    {
        this.cardNo = "028_JA_12";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "レンジャーたちのチームワーク";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.HedvigH_S;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Chipmunk;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "キャラクター１体を選び、このターン、そのキャラクターの(意志力)と同じ数だけ+１(攻撃力)する。";
    }
}
