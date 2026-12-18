using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_017_JA_12 : CardInfo
{
    public CardInfo_017_JA_12()
    {
        this.cardNo = "017_JA_12";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "ブルズアイ";
        this.cardName2 = "忠実なる愛馬";
        this.power = 4;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.GakuKumatori;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Toy };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.ToyStory;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【ハイヨー！】あなたの場に《ウッディ》か《ジェシー》という名前のキャラクターがいるなら、このキャラクターをプレイするコストの支払いは１(インク)減る。";
    }
}
