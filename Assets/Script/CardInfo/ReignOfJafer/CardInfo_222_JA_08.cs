using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_222_JA_08 : CardInfo
{
    public CardInfo_222_JA_08()
    {
        this.cardNo = "222_JA_08";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "窮余の策";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.LadyShalirin;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.RayaAndTheLastDragon;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "あなたの手札が０枚なら、手札が３枚になるまでカードを引く。そうでないなら、カードを好きな枚数選んで捨て、その後同じ数のカードを引く。";
    }
}
