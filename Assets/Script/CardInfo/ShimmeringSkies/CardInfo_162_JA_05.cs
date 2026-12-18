using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_162_JA_05 : CardInfo
{
    public CardInfo_162_JA_05()
    {
        this.cardNo = "162_JA_05";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "愛の扉";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GraceTran;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.BeautyAndTheBeast;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n キャラクターを好きな数選び、それらのキャラクターからそれぞれ２ダメージまで取り除く。";
    }
}
