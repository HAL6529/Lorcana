using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_169_JA_13 : CardInfo
{
    public CardInfo_169_JA_13()
    {
        this.cardNo = "169_JA_13";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "おったまげ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MattChapman;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "キャラクター１体を選び、このターン、-３(攻撃力)する。";
    }
}
