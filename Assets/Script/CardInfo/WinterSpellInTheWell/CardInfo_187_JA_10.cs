using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_187_JA_10 : CardInfo
{
    public CardInfo_187_JA_10()
    {
        this.cardNo = "187_JA_10";
        this.inkCost = 5;
        this.availableInk = false;
        this.cardName1 = "ニック・ワイルドニック・ワイルド";
        this.cardName2 = "不屈の捜査官";
        this.power = 5;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.CesarVergaraAndAlexAccorsi;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Ally, EnumController.Class.Detective };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift3 };
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.Zootopia;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "変身３（３(インク)を支払うことであなたの《ニック・ワイルド》の上にこのカードをプレイしてもよい。）\r\n 【事件解決】あなたのターンの間、あなたの探偵・キャラクター１体がチャレンジ中に他のキャラクター１体を退場させるたび、カードを１枚引く。";
    }
}
