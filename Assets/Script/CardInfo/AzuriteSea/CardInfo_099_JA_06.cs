using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_099_JA_06 : CardInfo
{
    public CardInfo_099_JA_06()
    {
        this.cardNo = "099_JA_06";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "銀河通信機";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JiahuiEvaGao;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.LiloAndStitch;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【リソース配分】１(インク)，このアイテムを退場させる ： ２(攻撃力)以下のキャラクター１体を選び、そのキャラクターのプレイヤーの手札に戻す。";
    }
}
