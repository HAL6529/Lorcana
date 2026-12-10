using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_038_JA_07 : CardInfo
{
    public CardInfo_038_JA_07()
    {
        this.cardNo = "038_JA_07";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "僕がいる場所";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AndreaFemerstrand;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.Bolt;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n カードを１枚引く。キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、護衛を得る。（あなたのキャラクターにチャレンジする対戦相手のキャラクターは、可能なら護衛を持つキャラクターを選ぶ。）";
    }
}
