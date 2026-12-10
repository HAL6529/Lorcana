using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_195_JA_06 : CardInfo
{
    public CardInfo_195_JA_06()
    {
        this.cardNo = "195_JA_06";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "あぶなイモの";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.NicolasKy;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.LiloAndStitch;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "以下から１つを選ぶ。\r\n ・キャラクター１体を選び、２ダメージを与える。\r\n ・アイテム１つを選び、退場させる。";
    }
}
