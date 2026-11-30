using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_129_JA_03 : CardInfo
{
    public CardInfo_129_JA_03()
    {
        this.cardNo = "129_JA_03";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "I've Got a Dream";
        this.cardName2 = "誰にでも夢はある";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MichelaCacciatore;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.Tangled;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n ロケーションにいるあなたのキャラクター１体を選び、レディする。そのキャラクターはこのターン、クエストできない。そのロケーションの(ロア値)と同じ数のロアを得る。";
    }
}
