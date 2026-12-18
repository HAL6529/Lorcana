using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_136_JA_02 : CardInfo
{
    public CardInfo_136_JA_02()
    {
        this.cardNo = "136_JA_02";
        this.inkCost = 1;
        this.availableInk = false;
        this.cardName1 = "王様の剣";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GakuKumatori;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.TheSwordInTheStone;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "(エグザード)，２(インク)： キャラクター１体を選び、このターン、そのキャラクターが受けているダメージと同じ数だけ+１(攻撃力)する。";
    }
}
