using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_083_JA_04 : CardInfo
{
    public CardInfo_083_JA_04()
    {
        this.cardNo = "083_JA_04";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "ペガサス";
        this.cardName2 = "雲の競走馬";
        this.power = 3;
        this.toughness = 3;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.BrianWeisz;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift3, EnumController.KeywordAvility.Evasive };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Hercules;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "変身３（３(インク)を支払うことであなたの《ペガサス》の上にこのカードをプレイしてもよい。）\r\n 回避（回避を持つキャラクターには回避を持つキャラクターだけがチャレンジできる。）\r\n 【乗って！】このキャラクターをプレイしたとき、それに変身を使ったなら、あなたのキャラクター全員はあなたの次のターンの始めまで、回避を得る。";
    }
}
