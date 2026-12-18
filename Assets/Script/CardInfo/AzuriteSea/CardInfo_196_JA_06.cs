using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_196_JA_06 : CardInfo
{
    public CardInfo_196_JA_06()
    {
        this.cardNo = "196_JA_06";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "I'm Still Here";
        this.cardName2 = "アイム・スティル・ヒア";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MikeParker;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.TreasurePlanet;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、耐久 +２を得る。カードを１枚引く。（耐久 +２を持つキャラクターに与えられるダメージは２減る。）";
    }
}
