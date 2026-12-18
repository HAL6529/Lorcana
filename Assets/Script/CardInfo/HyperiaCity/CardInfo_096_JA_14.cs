using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_096_JA_14 : CardInfo
{
    public CardInfo_096_JA_14()
    {
        this.cardNo = "096_JA_14";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ANOTHER TALE TO SPIN";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.DavidOtalora;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.TaleSpin;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n カードを１枚引く。他のプレイヤー１人を選び、そのプレイヤーとあなたはインク・ドロップを１つ得る。（インク・ドロップを１つ取り除いて１(インク)を支払える。）";
    }
}
