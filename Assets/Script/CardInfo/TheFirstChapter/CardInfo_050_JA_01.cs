using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_050_JA_01 : CardInfo
{
    public CardInfo_050_JA_01()
    {
        this.cardNo = "050_JA_01";
        this.inkCost = 6;
        this.availableInk = false;
        this.cardName1 = "マシュマロウ";
        this.cardName2 = "しぶとい守護者";
        this.power = 5;
        this.toughness = 5;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.KendallHaleAndAnhDang;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Frozen;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【丈夫で長持ち】このキャラクターがチャレンジ中に退場したとき、このカードをあなたの手札に戻してもよい。";
    }
}
