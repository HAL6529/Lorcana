using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_090_JA_12 : CardInfo
{
    public CardInfo_090_JA_12()
    {
        this.cardNo = "090_JA_12";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "女王";
        this.cardName2 = "欺きの姿";
        this.power = 5;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.EriWelli;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Villain, EnumController.Class.Queen, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "【邪悪なたくらみ】このキャラクターをプレイしたとき、カードを１枚引いてもよい。そうしたなら、各対戦相手はロアを２つ得る。\r\n 【妬み深い心】いずれかの対戦相手のロアがあなたより多い間、このキャラクターは +２(ロア値)される。";
    }
}
