using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_127_JA_12 : CardInfo
{
    public CardInfo_127_JA_12()
    {
        this.cardNo = "127_JA_12";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "Mr.インクレディブル";
        this.cardName2 = "怪力パパ";
        this.power = 6;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.HyunaLee;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Super, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift3 };
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.TheIncredibles;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "変身３（３(インク)を支払うことであなたの《Mr.インクレディブル》の上にこのカードをプレイしてもよい。）\r\n 【力を合わせて】このキャラクターはあなたの場の他のキャラクターと同じ数だけ+２(攻撃力)される。\r\n 【みんなでやろう！】あなたのスーパー・キャラクター１体が他のキャラクター１体にチャレンジするたび、カードを１枚引く。";
    }
}
