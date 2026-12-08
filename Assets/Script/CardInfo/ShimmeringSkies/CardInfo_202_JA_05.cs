using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_202_JA_05 : CardInfo
{
    public CardInfo_202_JA_05()
    {
        this.cardNo = "202_JA_05";
        this.inkCost = 6;
        this.availableInk = false;
        this.cardName1 = "スティールのクロミコン";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.DustinPanzino;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【スティールの光】(エグザード)：キャラクター１体を選び、１ダメージを与える。";
    }
}
