using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_069_JA_07 : CardInfo
{
    public CardInfo_069_JA_07()
    {
        this.cardNo = "069_JA_07";
        this.inkCost = 7;
        this.availableInk = false;
        this.cardName1 = "エルサ";
        this.cardName2 = "氷をつくりし者";
        this.power = 5;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.IanMacDonald;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Queen, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst, EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift4 };
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.Frozen;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "変身４（４(インク)を支払うことであなたの《エルサ》の上にこのカードをプレイしてもよい。）\r\n 【冬の氷壁】このキャラクターがクエストするたび、キャラクター１体を選び、エグザートしてもよい。あなたの場に《アナ》という名前のキャラクターがいて、そうしたなら、そのキャラクターはそれのプレイヤーの次のターンの始めにレディしない。";
    }
}
