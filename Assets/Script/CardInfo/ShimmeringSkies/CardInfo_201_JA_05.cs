using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_201_JA_05 : CardInfo
{
    public CardInfo_201_JA_05()
    {
        this.cardNo = "201_JA_05";
        this.inkCost = 4;
        this.availableInk = false;
        this.cardName1 = "甲冑";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GakuKumatori;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.TheSwordInTheStone;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【精巧な造り】(エグザード)：キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、耐久+２を得る。（耐久+２を持つキャラクターに与えられるダメージは２減る。）";
    }
}
