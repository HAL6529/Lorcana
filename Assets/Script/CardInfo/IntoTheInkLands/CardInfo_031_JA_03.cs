using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_031_JA_03 : CardInfo
{
    public CardInfo_031_JA_03()
    {
        this.cardNo = "031_JA_03";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ワイルドキャットのレンチ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.EllieHorie;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.TheJungleBook;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【修繕工事】(エグザード)： ロケーション１つを選び、２ダメージまで取り除く。";
    }
}
