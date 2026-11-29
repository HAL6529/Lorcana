using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_096_JA_02 : CardInfo
{
    public CardInfo_096_JA_02()
    {
        this.cardNo = "096_JA_02";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "BIBBIDI BOBBIDI BOO";
        this.cardName2 = "ビビディ・バビディ・ブー";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.LadyShalirin;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.Cinderella;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのキャラクター１体を選び、手札に戻すことでそのキャラクター以下のコストのキャラクター１枚をコストを支払わずにプレイする。";
    }
}
