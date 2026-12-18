using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_136_JA_01 : CardInfo
{
    public CardInfo_136_JA_01()
    {
        this.cardNo = "136_JA_01";
        this.inkCost = 4;
        this.availableInk = false;
        this.cardName1 = "真実の剣";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AndrewTrabbold;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.SleepingBeauty;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【悪を滅ぼし善に勝利を】このアイテムを退場させる：ヴィランズ・キャラクター１体を選び、退場させる。";
    }
}
