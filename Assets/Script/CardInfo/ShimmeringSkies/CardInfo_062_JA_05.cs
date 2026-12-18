using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_062_JA_05 : CardInfo
{
    public CardInfo_062_JA_05()
    {
        this.cardNo = "062_JA_05";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "知識と知恵の収集";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.HeidiNeunhoffer;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.TheSwordInTheStone;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "ロアを２つ得る。";
    }
}
