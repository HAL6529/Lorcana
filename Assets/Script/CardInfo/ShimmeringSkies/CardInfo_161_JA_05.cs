using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_161_JA_05 : CardInfo
{
    public CardInfo_161_JA_05()
    {
        this.cardNo = "161_JA_05";
        this.inkCost = 4;
        this.availableInk = false;
        this.cardName1 = "王族のかんしゃく";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MichelaCacciatoreAndGiuliaPriori;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.RobinHood;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "あなたのアイテムを好きな数退場させ、その後この方法で退場させたアイテムと同じ数のカードを引く。";
    }
}
