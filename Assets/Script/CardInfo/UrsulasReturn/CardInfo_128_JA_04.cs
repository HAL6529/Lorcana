using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_128_JA_04 : CardInfo
{
    public CardInfo_128_JA_04()
    {
        this.cardNo = "128_JA_04";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "A Pirate’s Life";
        this.cardName2 = "海賊の暮らし";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.ValentinaGraziuso;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.SingTogether6 };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.PeterPan;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "合唱６（あなたやあなたのチームメイトのキャラクターをコストの合計が６以上になるように好きな数(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n 各対戦相手はロアを２つ失う。ロアを２つ得る。";
    }
}
