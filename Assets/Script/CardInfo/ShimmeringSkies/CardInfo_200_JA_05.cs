using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_200_JA_05 : CardInfo
{
    public CardInfo_200_JA_05()
    {
        this.cardNo = "200_JA_05";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "アレンデールの盾";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.EvaWidermann;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Frozen;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【弾き逸らし】このアイテムを退場させる ： キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、耐久+１を得る。（耐久+１を持つキャラクターに与えられるダメージは１減る。）";
    }
}
