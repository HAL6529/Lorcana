using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_069_JA_05 : CardInfo
{
    public CardInfo_069_JA_05()
    {
        this.cardNo = "069_JA_05";
        this.inkCost = 9;
        this.availableInk = false;
        this.cardName1 = "ロビン・フッド";
        this.cardName2 = "機を見た乱入者";
        this.power = 6;
        this.toughness = 6;
        this.lore = 4;
        this.illustrator = EnumController.Illustrator.JamesReySanchez;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Ward };
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.RobinHood;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【あとは任せろ！】このキャラクターをプレイするコストの支払いは対戦相手のキャラクター全員が受けているダメージの合計と同じ数だけ１(インク)減る。\r\n 魔除（対戦相手はチャレンジ以外でこのキャラクターを選べない。）";
    }
}
