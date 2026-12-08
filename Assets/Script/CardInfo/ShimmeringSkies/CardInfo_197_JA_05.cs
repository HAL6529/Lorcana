using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_197_JA_05 : CardInfo
{
    public CardInfo_197_JA_05()
    {
        this.cardNo = "197_JA_05";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "When Will My Life Begin?";
        this.cardName2 = "自由への扉";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JaviSalas;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Tangled;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n キャラクター１体を選び、そのキャラクターはそれのプレイヤーの次のターンの間、チャレンジできない。カードを１枚引く。";
    }
}
