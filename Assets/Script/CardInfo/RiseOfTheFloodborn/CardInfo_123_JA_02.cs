using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_123_JA_02 : CardInfo
{
    public CardInfo_123_JA_02()
    {
        this.cardNo = "123_JA_02";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "ラーヤ";
        this.cardName2 = "ハートの指導者";
        this.power = 5;
        this.toughness = 3;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.AmberKommavongsa;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Shift4 };
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.RayaAndTheLastDragon;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "変身４（４(インク)を支払うことでこのカードをあなたの《ラーヤ》の上にプレイしてもよい。）\r\n 【クマンドラの勇者】このキャラクターがダメージを受けているキャラクター１体にチャレンジするたび、これはそのチャレンジによってダメージを受けない。";
    }
}
