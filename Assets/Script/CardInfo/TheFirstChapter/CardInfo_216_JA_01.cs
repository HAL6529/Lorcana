using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_216_JA_01 : CardInfo
{
    public CardInfo_216_JA_01()
    {
        this.cardNo = "216_JA_01";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "ティンカー・ベル";
        this.cardName2 = "でっかい妖精";
        this.power = 4;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.Cookie;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Ally, EnumController.Class.Fairy };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Shift4 };
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.PeterPan;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "変身４（４(インク)を支払うことでこのカードをあなたの《ティンカー・ベル》の上にプレイしてもよい。）\r\n 【ぐらぐら言わせてあげる！】このキャラクターをプレイしたとき、対戦相手の各キャラクターに１ダメージを与える。\r\n 【ちっさい海賊ね！】あなたのターンの間、このキャラクターがチャレンジ中に他のキャラクター１体を退場させるたび、対戦相手のキャラクター１体を選び、２ダメージを与えてもよい。";
    }
}
