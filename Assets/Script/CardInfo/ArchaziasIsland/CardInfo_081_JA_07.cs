using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_081_JA_07 : CardInfo
{
    public CardInfo_081_JA_07()
    {
        this.cardNo = "081_JA_07";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "すばらしいマドリガル家";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.CristianRomero;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n ロアを１つ得る。カードを１枚引く。";
    }
}
