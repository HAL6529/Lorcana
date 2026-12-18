using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_157_JA_14 : CardInfo
{
    public CardInfo_157_JA_14()
    {
        this.cardNo = "157_JA_14";
        this.inkCost = 7;
        this.availableInk = true;
        this.cardName1 = "シンデレラ";
        this.cardName2 = "ファッション界のシンデレラ";
        this.power = 4;
        this.toughness = 6;
        this.lore = 3;
        this.illustrator = EnumController.Illustrator.MaxineVee;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift5 };
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.Cinderella;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "変身５（５(インク)を支払うことであなたの《シンデレラ》の上にこのカードをプレイしてもよい。）\r\n 【特注仕立て】あなたのターン終了時、あなたのデッキの上からカードを２枚見てもよい。そのうち１枚をデッキの一番上か一番下に、もう１枚をエグザートかつ裏向きでインクウェルに置く。";
    }
}
