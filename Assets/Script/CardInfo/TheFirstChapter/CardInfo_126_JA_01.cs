using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_126_JA_01 : CardInfo
{
    public CardInfo_126_JA_01()
    {
        this.cardNo = "126_JA_01";
        this.inkCost = 6;
        this.availableInk = false;
        this.cardName1 = "テ・カァ";
        this.cardName2 = "焦熱のもの";
        this.power = 8;
        this.toughness = 6;
        this.lore = 0;
        this.illustrator = EnumController.Illustrator.KamilMurzyn;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Villain, EnumController.Class.Deity };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Reckless };
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "暴勇（このキャラクターはクエストできず、可能ならチャレンジする。）";
    }
}
