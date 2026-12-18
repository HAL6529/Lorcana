using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_028_JA_01 : CardInfo
{
    public CardInfo_028_JA_01()
    {
        this.cardNo = "028_JA_01";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "癒しのきらめき";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.PhillipKruse;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Tangled;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "キャラクター１体を選び、２ダメージまで取り除く。";
    }
}
