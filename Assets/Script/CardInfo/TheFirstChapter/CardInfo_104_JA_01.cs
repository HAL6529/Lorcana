using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_104_JA_01 : CardInfo
{
    public CardInfo_104_JA_01()
    {
        this.cardNo = "104_JA_01";
        this.inkCost = 7;
        this.availableInk = true;
        this.cardName1 = "アラジン";
        this.cardName2 = "無法の英雄";
        this.power = 5;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.NicholasKole;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Shift5 };
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "変身５（５(インク)を支払うことでこのカードをあなたの《アラジン》の上にプレイしてもよい。）\r\n 【大胆なる奪取】 あなたのターンの間、このキャラクターがチャレンジ中に他のキャラクター１体を退場させるたび、ロアを２つ得て、各対戦相手はロアを２つ失う。";
    }
}
