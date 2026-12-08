using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_204_JA_05 : CardInfo
{
    public CardInfo_204_JA_05()
    {
        this.cardNo = "204_JA_05";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "７人のこびとの鉱山";
        this.cardName2 = "堅牢なる要塞";
        this.power = 2;
        this.toughness = 6;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AlexaRockman;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.SleepingBeauty;
        this.type = EnumController.Type.Location;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【山の拠点】あなたの各ターンに一度、あなたがキャラクターをここに移動させたとき、キャラクター１体を選び、１ダメージを与えてもよい。移動したキャラクターが騎士なら、代わりに２ダメージを与える。";
    }
}
