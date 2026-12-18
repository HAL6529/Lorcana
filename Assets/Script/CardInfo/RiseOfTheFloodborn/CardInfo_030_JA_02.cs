using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_030_JA_02 : CardInfo
{
    public CardInfo_030_JA_02()
    {
        this.cardNo = "030_JA_02";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "PAINTING THE ROSES RED";
        this.cardName2 = "バラの花を赤く塗ろうよ";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MattChapman;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.AliceInWonderland;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n キャラクターを２体まで選び、このターン、それぞれを -１(攻撃力)する。カードを１枚引く。";
    }
}
