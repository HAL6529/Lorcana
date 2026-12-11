using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_083_JA_08 : CardInfo
{
    public CardInfo_083_JA_08()
    {
        this.cardNo = "083_JA_08";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "スカラベ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.CarlosRuiz;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【幻コロガシ】(エグザード)，２(インク)：あなたの捨て札からイリュージョン・キャラクター・カード１枚を手札に戻す。";
    }
}
