using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_165_JA_04 : CardInfo
{
    public CardInfo_165_JA_04()
    {
        this.cardNo = "165_JA_04";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "なんてたくさんの宝物";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MattGaser;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.TheLittleMermaid;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト６以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたの捨て札からアイテム・カードを２枚まで手札に戻す。";
    }
}
