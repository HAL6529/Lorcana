using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_095_JA_01 : CardInfo
{
    public CardInfo_095_JA_01()
    {
        this.cardNo = "095_JA_01";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "MOTHER KNOWS BEST";
        this.cardName2 = "お母様はあなたの味方";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.R_laBarberaAndL_Giammichele;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Tangled;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n　キャラクター１体を選び、そのキャラクターのプレイヤーの手札に戻す。";
    }
}
