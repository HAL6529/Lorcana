using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_026_JA_04 : CardInfo
{
    public CardInfo_026_JA_04()
    {
        this.cardNo = "026_JA_04";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "帰ってきたブルーノ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.CristianRomero;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "あなたの捨て札からキャラクター・カード１枚を手札に戻す。その後キャラクター１体を選び、２ダメージまで取り除く。";
    }
}
