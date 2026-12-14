using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_139_JA_13 : CardInfo
{
    public CardInfo_139_JA_13()
    {
        this.cardNo = "139_JA_13";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "悲鳴ボンベ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.LuisHuerta;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.MonstersInc;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【予測不能な悲鳴】(エグザード)，２(インク)：あなたのインクウェルにあるすべてのカードをエグザートする。対戦相手の２(攻撃力)以下のキャラクター１体を選び、エグザートする。";
    }
}
