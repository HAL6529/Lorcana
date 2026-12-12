using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_085_JA_12 : CardInfo
{
    public CardInfo_085_JA_12()
    {
        this.cardNo = "085_JA_12";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "バズ・ライトイヤー";
        this.cardName2 = "さあ！来い！";
        this.power = 4;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MaxGrecke;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Toy, EnumController.Class.Captain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.ToyStory;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【秘密の任務】あなたがキャラクター以外をプレイするために２(インク)以下を支払うたび、カードを１枚引き、その後カードを１枚選んで捨てる。\r\n 【世界一カッコいいオモチャ】あなたがキャラクターをプレイするために２(インク)以下を支払うたび、ダメージを受けている対戦相手のキャラクター１体を選び、１ダメージを与える。";
    }
}
