using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_197_JA_11 : CardInfo
{
    public CardInfo_197_JA_11()
    {
        this.cardNo = "197_JA_11";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "暗黒の世界に羽ばたく恐怖の影！";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.EriWelli;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.DarkwingDuck;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "対戦相手のキャラクター１体を選び、２ダメージを与える。あなたの場に《ダークウィング・ダック》という名前のキャラクターがいるなら、代わりに３ダメージを与える。";
    }
}
