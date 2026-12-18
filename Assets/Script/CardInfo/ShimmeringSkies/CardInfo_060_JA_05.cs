using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_060_JA_05 : CardInfo
{
    public CardInfo_060_JA_05()
    {
        this.cardNo = "060_JA_05";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "ネコババ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AndyEstradaAndStefanoZanchi;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "カードを３枚引く。";
    }
}
