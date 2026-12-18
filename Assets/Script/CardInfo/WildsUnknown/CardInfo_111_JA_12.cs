using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_111_JA_12 : CardInfo
{
    public CardInfo_111_JA_12()
    {
        this.cardNo = "111_JA_12";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ジングル・ジョー";
        this.cardName2 = "シドのおもちゃ";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.RandyBishop;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Toy };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.ToyStory;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【消える光】あなたのターンの間、あなたの他のトイ・キャラクター１体が退場するたび、あなたのキャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、回避を得る。（回避を持つキャラクターには回避を持つキャラクターだけがチャレンジできる。）";
    }
}
