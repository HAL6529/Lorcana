using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_053_JA_02 : CardInfo
{
    public CardInfo_053_JA_02()
    {
        this.cardNo = "053_JA_02";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "マーリン";
        this.cardName2 = "変身の匠";
        this.power = 1;
        this.toughness = 5;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MatthewRobertDavies;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Mentor, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.TheSwordInTheStone;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【知恵の戦い】あなたの他のキャラクター１体が場からあなたの手札に戻るたび、このキャラクターはこのターン、+１(ロア値)される。";
    }
}
