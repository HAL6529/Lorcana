using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_132_JA_05 : CardInfo
{
    public CardInfo_132_JA_05()
    {
        this.cardNo = "132_JA_05";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "力の魔法薬";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.KendallHale;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【悪徳の調合薬】１(インク)，このアイテムを退場させる ： キャラクター１体を選び、このターン、+３(攻撃力)する。ヴィランズ・キャラクターが選ばれたなら、代わりに+４(攻撃力)する。";
    }
}
