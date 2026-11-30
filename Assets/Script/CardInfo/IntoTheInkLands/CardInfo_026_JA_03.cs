using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_026_JA_03 : CardInfo
{
    public CardInfo_026_JA_03()
    {
        this.cardNo = "026_JA_03";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "傷をいやせ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MonicaCatalano;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.Tangled;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n キャラクター１体を選び、３ダメージまで取り除く。カードを１枚引く。";
    }
}
