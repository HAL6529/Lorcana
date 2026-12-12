using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_114_JA_12 : CardInfo
{
    public CardInfo_114_JA_12()
    {
        this.cardNo = "114_JA_12";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ハンド・イン・ザ・ボックス";
        this.cardName2 = "シドのおもちゃ";
        this.power = 2;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JeremyAdams;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Toy };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.ToyStory;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【バネ仕掛け】あなたの捨て札からトイ・キャラクター・カード１枚をデッキの一番下に置くことでこのキャラクターをコストを支払わずにプレイしてもよい。";
    }
}
