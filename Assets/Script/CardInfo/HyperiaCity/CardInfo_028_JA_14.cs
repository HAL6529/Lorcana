using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_028_JA_14 : CardInfo
{
    public CardInfo_028_JA_14()
    {
        this.cardNo = "028_JA_14";
        this.inkCost = 9;
        this.availableInk = true;
        this.cardName1 = "NEVER TOO FAR APART";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.PalomaSauvage;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.SingTogether9 };
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "合唱９（あなたやあなたのチームメイトのキャラクターをコストの合計が９以上になるように好きな数(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのデッキの上からカードを９枚見る。歌声を持つキャラクター・カードを３枚まで公開し手札に加える。残りを好きな順番でデッキの一番下に置く。";
    }
}
