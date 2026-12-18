using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_007_JA_01 : CardInfo
{
    public CardInfo_007_JA_01()
    {
        this.cardNo = "007_JA_01";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "ヘイヘイ";
        this.cardName2 = "おやつ見っけ!";
        this.power = 1;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JennaGray;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Support };
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "支援（このキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、これの(攻撃力)をそれの(攻撃力)に加えてもよい。）";
    }
}
