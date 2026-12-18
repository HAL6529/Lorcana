using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_030_JA_12 : CardInfo
{
    public CardInfo_030_JA_12()
    {
        this.cardNo = "030_JA_12";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "YOU'VE GOT A FRIEND IN ME";
        this.cardName2 = "君はともだち";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.NatalieDombois;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.ToyStory;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのデッキの上からカードを４枚見る。トイ・キャラクター・カードを２枚まで公開し手札に加えてもよい。残りを好きな順番でデッキの一番下に置く。";
    }
}
