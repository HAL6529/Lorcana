using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_030_JA_01 : CardInfo
{
    public CardInfo_030_JA_01()
    {
        this.cardNo = "030_JA_01";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "PART OF YOUR WORLD";
        this.cardName2 = "パート・オブ・ユア・ワールド";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.SamantaErdini;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.TheLittleMermaid;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n　あなたの捨て札からキャラクター・カード１枚を手札に戻す。";
    }
}
