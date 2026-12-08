using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_061_JA_05 : CardInfo
{
    public CardInfo_061_JA_05()
    {
        this.cardNo = "061_JA_05";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "We Know the Way";
        this.cardName2 = "もっと遠くへ";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JakeMurphy;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたの捨て札からカード１枚を選び、デッキに加えてシャッフルする。あなたのデッキの一番上のカードを公開する。それが選ばれたカードと同じ名前なら、コストを支払わずにプレイしてもよい。公開したカードがプレイされていないなら、手札に加える。";
    }
}
