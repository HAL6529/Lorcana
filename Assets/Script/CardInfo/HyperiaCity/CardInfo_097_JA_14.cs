using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_097_JA_14 : CardInfo
{
    public CardInfo_097_JA_14()
    {
        this.cardNo = "097_JA_14";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "これはビジネスだ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GiuliaRiva;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility> ();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.TaleSpin;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "対戦相手１人を選び、そのプレイヤーは以下から１つを選ぶ。\r\n • その対戦相手は手札を公開し、あなたが選んだカード１枚を捨てる。その対戦相手はインク・ドロップを２つ得る。（インク・ドロップを１つ取り除いて１(インク)を支払える。）\r\n • あなたはカードを１枚引き、インク・ドロップを２つ得る。";
    }
}
