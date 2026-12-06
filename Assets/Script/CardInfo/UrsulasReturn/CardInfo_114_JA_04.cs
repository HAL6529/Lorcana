using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_114_JA_04 : CardInfo
{
    public CardInfo_114_JA_04()
    {
        this.cardNo = "114_JA_04";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "ムーラン";
        this.cardName2 = "精鋭弓手";
        this.power = 2;
        this.toughness = 6;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.NicolaSaviori;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift5 };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "変身５ \r\n 【直射手】このキャラクターをプレイしたとき、それに変身を使ったなら、これはこのターン、+３(攻撃力)される。\r\n 【三重矢】あなたのターンの間、このキャラクターがチャレンジ中に他のキャラクター１体にダメージを与えるたび、その２体以外のキャラクターを２体まで選び、それらのキャラクターに同じ数のダメージを与える。";
    }
}
