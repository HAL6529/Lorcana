using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_040_JA_07 : CardInfo
{
    public CardInfo_040_JA_07()
    {
        this.cardNo = "040_JA_07";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "The Family Madrigal";
        this.cardName2 = "ふしぎなマドリガル家";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JuanDiegoLeon;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber, EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト５以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのデッキの上からカードを５枚見る。マドリガル家・キャラクター・カードと歌・カードをそれぞれ１枚まで公開し手札に加えてもよい。残りを好きな順番でデッキの一番上に置く。";
    }
}
