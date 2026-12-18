using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_060_JA_12 : CardInfo
{
    public CardInfo_060_JA_12()
    {
        this.cardNo = "060_JA_12";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "ルイーサ・マドリガル";
        this.cardName2 = "自信家の登山家";
        this.power = 6;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MaliaEwart;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Ally, EnumController.Class.Madrigal };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift3 };
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "変身３（３(インク)を支払うことであなたの《ルイーサ・マドリガル》の上にこのカードをプレイしてもよい。）\r\n 【私に任せな】１(インク)：あなたのキャラクター１体を選び、そのキャラクターからダメージを１つまで、このキャラクターに移動する。その後、このキャラクターが３ダメージ以上受けているなら、このキャラクターからすべてのダメージを、選んだ対戦相手のキャラクター１体に移動する。";
    }
}
