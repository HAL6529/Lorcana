using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_190_JA_01 : CardInfo
{
    public CardInfo_190_JA_01()
    {
        this.cardNo = "190_JA_01";
        this.inkCost = 5;
        this.availableInk = false;
        this.cardName1 = "シンバ";
        this.cardName2 = "正統後継者";
        this.power = 3;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.Cookie;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Prince };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【やるべきことはわかってる】あなたのターンの間、このキャラクターがチャレンジ中に他のキャラクター１体を退場させるたび、ロアを１つ得る。";
    }
}
