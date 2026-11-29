using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_041_JA_02 : CardInfo
{
    public CardInfo_041_JA_02()
    {
        this.cardNo = "041_JA_02";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "フェアリーゴッドマザー";
        this.cardName2 = "神秘の武器職人";
        this.power = 3;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.FilipeLaurentino;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Mentor, EnumController.Class.Fairy };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Shift2 };
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.Cinderella;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "変身２（２(インク)を支払うことでこのカードをあなたの《フェアリーゴッドマザー》の上にプレイしてもよい。）\r\n 【馬車はいいわ、剣にしましょ】このキャラクターがクエストするたび、あなたのキャラクター全員はこのターン、果敢 +３と「このキャラクターがチャレンジ中に退場したとき、このカードをあなたの手札に戻す。」を得る。（果敢 +３を持つキャラクターはチャレンジしている間、+３(攻撃力)される。）";
    }
}
