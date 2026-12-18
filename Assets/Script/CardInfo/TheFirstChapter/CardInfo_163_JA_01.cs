using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_163_JA_01 : CardInfo
{
    public CardInfo_163_JA_01()
    {
        this.cardNo = "163_JA_01";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "LET IT GO";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MilicaCelikovic;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Frozen;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト５以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n キャラクター１体を選び、そのキャラクターのプレイヤーのインクウェルにエグザートかつ裏向きで置く。";
    }
}
