using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_065_JA_01 : CardInfo
{
    public CardInfo_065_JA_01()
    {
        this.cardNo = "065_JA_01";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "REFLECTION";
        this.cardName2 = "リフレクション";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.KevinHong;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "（コスト１以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n　あなたのデッキの上からカードを３枚見る。それらを好きな順番でデッキの一番上に置く。";
    }
}
