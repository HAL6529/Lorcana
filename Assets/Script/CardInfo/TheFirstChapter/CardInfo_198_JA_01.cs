using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_198_JA_01 : CardInfo
{
    public CardInfo_198_JA_01()
    {
        this.cardNo = "198_JA_01";
        this.inkCost = 5;
        this.availableInk = false;
        this.cardName1 = "剣をふるえ!";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.PeterBrockhammer;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.BeautyAndTheBeast;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト５以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n 対戦相手の各キャラクターに２ダメージを与える。";
    }
}
