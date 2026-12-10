using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_109_JA_07 : CardInfo
{
    public CardInfo_109_JA_07()
    {
        this.cardNo = "109_JA_07";
        this.inkCost = 8;
        this.availableInk = true;
        this.cardName1 = "ジョン・シルバー";
        this.cardName2 = "執念深い海賊";
        this.power = 6;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.NicholasKole;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Villain, EnumController.Class.Alien, EnumController.Class.Pirate, EnumController.Class.Captain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald, EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Resist1 };
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.TreasurePlanet;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【荒事のお誘い】このターンに対戦相手のキャラクターがダメージを受けていたなら、このキャラクターをプレイするコストの支払いは２(インク)減る。\r\n 耐久 +１（このキャラクターに与えられるダメージは１減る。）\r\n 【俺ァ甘くなったわけじゃねェ！】あなたが歌ではないアクションをプレイするたび、キャラクター１体を選び、１ダメージを与えてもよい。";
    }
}
