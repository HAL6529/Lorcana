using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_041_JA_08 : CardInfo
{
    public CardInfo_041_JA_08()
    {
        this.cardNo = "041_JA_08";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "人間の心なんて";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.ThereseVildefall;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber, EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.LadyAndTheTramp;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "２(攻撃力)以下のキャラクター１体を選び、そのキャラクターのプレイヤーの手札に戻す。あなたの捨て札からキャラクター・カード１枚を手札に戻す。";
    }
}
