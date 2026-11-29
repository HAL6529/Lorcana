using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_138_JA_01 : CardInfo
{
    public CardInfo_138_JA_01()
    {
        this.cardNo = "138_JA_01";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "オーロラ";
        this.cardName2 = "ブライア・ローズ";
        this.power = 2;
        this.toughness = 5;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.RosaliaRadosti;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.SleepingBeauty;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【和みの美】このキャラクターをプレイしたとき、キャラクター１体を選び、このターン、-２(攻撃力)する。";
    }
}
