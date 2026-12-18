using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_201_JA_02 : CardInfo
{
    public CardInfo_201_JA_02()
    {
        this.cardNo = "201_JA_02";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "持つんだ熱い心";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JaredNickerlAndAlexAccorsi;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n　キャラクター１体を選び、あなたの場のキャラクターと同じ数のダメージを与える。";
    }
}
