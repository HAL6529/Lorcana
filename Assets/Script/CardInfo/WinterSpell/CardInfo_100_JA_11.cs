using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_100_JA_11 : CardInfo
{
    public CardInfo_100_JA_11()
    {
        this.cardNo = "100_JA_11";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "レトロ進化装置";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MattChapman;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.DarkwingDuck;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【恐竜になれ】(エグザード)，１(インク)，あなたのキャラクター１体を選び、退場させる：「退場させたキャラクターのコスト＋２」以下のコストのキャラクター１枚をコストを支払わずにプレイする。";
    }
}
