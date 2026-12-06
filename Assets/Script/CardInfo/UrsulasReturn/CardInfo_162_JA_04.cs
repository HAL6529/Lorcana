using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_162_JA_04 : CardInfo
{
    public CardInfo_162_JA_04()
    {
        this.cardNo = "162_JA_04";
        this.inkCost = 8;
        this.availableInk = false;
        this.cardName1 = "Dig a Little Deeper";
        this.cardName2 = "もう一度考えて";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.RachelElese;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.SingTogether8 };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.ThePrincessAndTheFrog;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "合唱８（あなたやあなたのチームメイトのキャラクターをコストの合計が８以上になるように好きな数(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのデッキの上からカードを７枚見る。そのうち２枚を手札に加える。残りを好きな順番でデッキの一番下に置く。";
    }
}
