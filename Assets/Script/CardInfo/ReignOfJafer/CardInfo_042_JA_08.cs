using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_042_JA_08 : CardInfo
{
    public CardInfo_042_JA_08()
    {
        this.cardNo = "042_JA_08";
        this.inkCost = 9;
        this.availableInk = false;
        this.cardName1 = "悩まずに生きることさ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GianlucaBarone;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.SingTogether9 };
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "合唱９（あなたやあなたのチームメイトのキャラクターをコストの合計が９以上になるように好きな数(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたの捨て札からキャラクター・カードを３枚まで手札に戻す。このターン、あなたが次にキャラクターをプレイするコストの支払いは２(インク)減る。";
    }
}
