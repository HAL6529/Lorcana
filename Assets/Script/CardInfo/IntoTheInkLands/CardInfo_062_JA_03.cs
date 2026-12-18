using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_062_JA_03 : CardInfo
{
    public CardInfo_062_JA_03()
    {
        this.cardNo = "062_JA_03";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "土壇場の奮闘";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MarianaMoreno;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "対戦相手のキャラクター１体を選び、エグザートする。その後あなたのキャラクター１体を選び、そのキャラクターはこのターン、果敢+２を得る。（果敢+２を持つキャラクターはチャレンジしている間、+２(攻撃力)される。）";
    }
}
