using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_194_JA_06 : CardInfo
{
    public CardInfo_194_JA_06()
    {
        this.cardNo = "194_JA_06";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "ジョン・シルバー";
        this.cardName2 = "鉄甲船長";
        this.power = 6;
        this.toughness = 6;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.DiegoMachuca;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Villain, EnumController.Class.Alien, EnumController.Class.Pirate, EnumController.Class.Captain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift5, EnumController.KeywordAvility.Resist2 };
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.TreasurePlanet;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "変身５（５(インク)を支払うことであなたの《ジョン・シルバー》の上にこのカードをプレイしてもよい。）\r\n 耐久 +２（このキャラクターに与えられるダメージは２減る。）\r\n 【ボケッとしてんじゃねえ！】あなたのターン開始時、レディしている対戦相手の各キャラクターに１ダメージを与える。";
    }
}
