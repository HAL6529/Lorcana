using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_063_JA_14 : CardInfo
{
    public CardInfo_063_JA_14()
    {
        this.cardNo = "063_JA_14";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "UN POCO LOCO";
        this.cardName2 = "ウン・ポコ・ロコ";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.BoliNolascoAndCesarVergara;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.SingTogether3 };
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.Coco;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "合唱３（あなたやあなたのチームメイトのキャラクターをコストの合計が３以上になるように好きな数(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのキャラクター２体を選ぶ。それらのキャラクターのうち１体でもコスト３以下なら、両方のキャラクターをあなたの手札に戻す。";
    }
}
