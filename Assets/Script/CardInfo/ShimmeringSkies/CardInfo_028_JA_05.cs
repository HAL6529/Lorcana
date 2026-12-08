using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_028_JA_05 : CardInfo
{
    public CardInfo_028_JA_05()
    {
        this.cardNo = "028_JA_05";
        this.inkCost = 6;
        this.availableInk = false;
        this.cardName1 = "化けの皮はがしてやる";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.NicolaSaviori;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "（コスト６以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n カードの名前１つを指定する。あなたの捨て札からその名前のすべてのキャラクター・カードを手札に戻す。";
    }
}
