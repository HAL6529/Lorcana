using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_096_JA_03 : CardInfo
{
    public CardInfo_096_JA_03()
    {
        this.cardNo = "096_JA_03";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "縁組次第";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MaxineVee;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n カードを２枚引き、その後カードを１枚選んで捨てる。";
    }
}
