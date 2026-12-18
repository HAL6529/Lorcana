using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_207_JA_04 : CardInfo
{
    public CardInfo_207_JA_04()
    {
        this.cardNo = "207_JA_04";
        this.inkCost = 7;
        this.availableInk = true;
        this.cardName1 = "大丈夫、家族がいる";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MarineJosephine;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.SingTogether7 };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "合唱７（あなたやあなたのチームメイトのキャラクターをコストの合計が７以上になるように好きな数(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのデッキの上からカードを５枚見る。キャラクター・カードを２枚まで公開し手札に加えてもよい。残りを好きな順番でデッキの一番下に置く。";
    }
}
