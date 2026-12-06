using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_058_JA_04 : CardInfo
{
    public CardInfo_058_JA_04()
    {
        this.cardNo = "058_JA_04";
        this.inkCost = 7;
        this.availableInk = true;
        this.cardName1 = "アースラ";
        this.cardName2 = "大海の魔女王";
        this.power = 4;
        this.toughness = 7;
        this.lore = 3;
        this.illustrator = EnumController.Illustrator.LadyShalirin;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Villain, EnumController.Class.Queen, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift5 };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.TheLittleMermaid;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "変身５（５(インク)を支払うことであなたの《アースラ》の上にこのカードをプレイしてもよい。）\r\n 【あたしが支配者だよ！】このキャラクターがクエストするたび、キャラクター１体を選び、エグザートする。\r\n 【この女王にひれ伏すのだ！】他のキャラクターは歌を歌うためにできない。";
    }
}
