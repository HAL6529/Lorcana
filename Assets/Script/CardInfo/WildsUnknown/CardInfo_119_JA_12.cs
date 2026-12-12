using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_119_JA_12 : CardInfo
{
    public CardInfo_119_JA_12()
    {
        this.cardNo = "119_JA_12";
        this.inkCost = 4;
        this.availableInk = false;
        this.cardName1 = "ベイビーフェイス";
        this.cardName2 = "シドのおもちゃのリーダー";
        this.power = 3;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MaorSharvit;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Toy };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.ToyStory;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【ネジの締め直し】あなたがカードをプレイするために２(インク)以下を支払うたび、キャラクター１体を選び、このターン、+２(攻撃力)する。\r\n 【移植用パーツ】あなたのターンの間、あなたの他のキャラクター１体が退場するたび、カードを１枚引く。";
    }
}
