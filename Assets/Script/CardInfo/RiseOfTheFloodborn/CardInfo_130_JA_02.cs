using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_130_JA_02 : CardInfo
{
    public CardInfo_130_JA_02()
    {
        this.cardNo = "130_JA_02";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "野心と牙";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JakeParker;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのキャラクター１体を選び、２ダメージを与えることで他のキャラクター１体を選び、２ダメージを与える。";
    }
}
