using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_015_JA_12 : CardInfo
{
    public CardInfo_015_JA_12()
    {
        this.cardNo = "015_JA_12";
        this.inkCost = 5;
        this.availableInk = false;
        this.cardName1 = "ウッディ";
        this.cardName2 = "ジャングルの案内人";
        this.power = 1;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.JochemVanGool;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Toy };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.ToyStory;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "変身３（３(インク)を支払うことであなたの《ウッディ》の上にこのカードをプレイしてもよい。）\r\n 【さあ進もうぜ】このキャラクターがクエストするたび、カードを１枚引く。その後、コスト２以下のキャラクター１枚をコストを支払わずにプレイしてもよい。\r\n 【みんな集まってくれ】あなたの他のトイ・キャラクターは +１(意志力)される。";
    }
}
