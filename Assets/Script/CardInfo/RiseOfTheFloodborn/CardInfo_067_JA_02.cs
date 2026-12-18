using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_067_JA_02 : CardInfo
{
    public CardInfo_067_JA_02()
    {
        this.cardNo = "067_JA_02";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "ややこしい道しるべ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AndrewTrabbold;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.AliceInWonderland;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【ふしぎの国へ】 このアイテムを退場させる ： あなたのキャラクター１体を選び、手札に戻す。";
    }
}
