using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_063_JA_05 : CardInfo
{
    public CardInfo_063_JA_05()
    {
        this.cardNo = "063_JA_05";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "魔法の援け";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.LucaPinelli;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "キャラクター１体を選び、そのキャラクターはこのターン、果敢+３と「このキャラクターがチャレンジ中に退場したとき、このカードをあなたの手札に戻す。」を得る。（果敢+３を持つキャラクターはチャレンジしている間、+３(攻撃力)される。）";
    }
}
