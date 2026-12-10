using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_060_JA_06 : CardInfo
{
    public CardInfo_060_JA_06()
    {
        this.cardNo = "060_JA_06";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "祝えなんでもない日";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GeoffreyBoudout;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.AliceInWonderland;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト１以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n 各対戦相手は自分のデッキの上からカードを２枚捨て札に置く。";
    }
}
