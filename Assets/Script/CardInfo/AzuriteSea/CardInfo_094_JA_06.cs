using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_094_JA_06 : CardInfo
{
    public CardInfo_094_JA_06()
    {
        this.cardNo = "094_JA_06";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "乗り込めー！";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.ToniBruno;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.PeterPan;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "キャラクター１体を選び、このターン、+２(攻撃力)する。海賊・キャラクターが選ばれたなら、代わりに+３(攻撃力)する。";
    }
}
