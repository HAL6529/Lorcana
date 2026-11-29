using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_207_JA_01 : CardInfo
{
    public CardInfo_207_JA_01()
    {
        this.cardNo = "207_JA_01";
        this.inkCost = 8;
        this.availableInk = false;
        this.cardName1 = "エルサ";
        this.cardName2 = "冬の精霊";
        this.power = 4;
        this.toughness = 6;
        this.lore = 3;
        this.illustrator = EnumController.Illustrator.MatthewRobertDavies;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Queen, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Shift6 };
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Frozen;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "変身６（６(インク)を支払うことでこのカードをあなたの《エルサ》の上にプレイしてもよい。）\r\n 【瞬間凍結】このキャラクターをプレイしたとき、キャラクターを２体まで選び、エグザートする。それらのキャラクターはそれらのプレイヤーの次のターンの始めにレディしない。";
    }
}
