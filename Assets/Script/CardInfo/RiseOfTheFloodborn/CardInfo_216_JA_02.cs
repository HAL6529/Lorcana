using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_216_JA_02 : CardInfo
{
    public CardInfo_216_JA_02()
    {
        this.cardNo = "216_JA_02";
        this.inkCost = 4;
        this.availableInk = false;
        this.cardName1 = "ナマーリ";
        this.cardName2 = "朝霧";
        this.power = 2;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JennaGray;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Villain, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Bodyguard };
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.RayaAndTheLastDragon;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "護衛（このキャラクターをエグザートで場に出してもよい。あなたのキャラクターにチャレンジする対戦相手のキャラクターは、可能なら護衛を持つキャラクターを選ぶ。）\r\n 【双剣】このキャラクターはレディしているキャラクターにチャレンジできる。";
    }
}
