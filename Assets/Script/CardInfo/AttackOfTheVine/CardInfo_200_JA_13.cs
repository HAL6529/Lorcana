using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_200_JA_13 : CardInfo
{
    public CardInfo_200_JA_13()
    {
        this.cardNo = "200_JA_13";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "全部あんたのせいよ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JuanDiegoLeon;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.Tangled;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "あなたのターンの間、あなたがこのカードを捨てたとき、あなたの捨て札からこれをプレイしてもよい。（すべてのコストを支払う。）\r\n キャラクター１体を選び、２ダメージを与える。";
    }
}
