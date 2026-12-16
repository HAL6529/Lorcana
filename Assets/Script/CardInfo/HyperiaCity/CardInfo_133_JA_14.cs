using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_133_JA_14 : CardInfo
{
    public CardInfo_133_JA_14()
    {
        this.cardNo = "133_JA_14";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "引き裂かれた切れ端";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.Kyeri;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.Coco;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【懐かしい想い出】(エグザード)，１(インク)：あなたの捨て札にカードが１０枚以上あるなら、カードを１枚引く。\r\n 【再びひとつに】このカードがあなたのデッキから捨て札に置かれたとき、あなたの場に《リヴェラ家の写真》という名前のアイテムがあるなら、あなたの捨て札からこれをコストを支払わずにプレイしてもよい。";
    }
}
