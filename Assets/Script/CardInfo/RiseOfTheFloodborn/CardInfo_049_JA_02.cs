using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_049_JA_02 : CardInfo
{
    public CardInfo_049_JA_02()
    {
        this.cardNo = "049_JA_02";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "マダム・ミム";
        this.cardName2 = "ヘビ";
        this.power = 3;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.BrianWeisz;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Villain, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.TheSwordInTheStone;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【逃がすもんか！】このキャラクターをプレイしたとき、あなたの他のキャラクター１体を選び、手札に戻さないかぎり、これを退場させる。";
    }
}
