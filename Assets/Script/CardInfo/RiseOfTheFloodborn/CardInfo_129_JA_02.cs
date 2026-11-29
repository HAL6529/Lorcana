using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_129_JA_02 : CardInfo
{
    public CardInfo_129_JA_02()
    {
        this.cardNo = "129_JA_02";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "GO THE DISTANCE";
        this.cardName2 = "ゴー・ザ・ディスタンス";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GakuKumatori;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.Hercules;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n ダメージを受けているあなたのキャラクター１体を選び、レディする。そのキャラクターはこのターン、クエストできない。カードを１枚引く。";
    }
}
