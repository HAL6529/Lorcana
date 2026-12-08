using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_100_JA_05 : CardInfo
{
    public CardInfo_100_JA_05()
    {
        this.cardNo = "100_JA_05";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "エメラルドのクロミコン";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.DustinPanzino;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【エメラルドの光】対戦相手のターンの間、あなたのキャラクター１体が退場するたび、キャラクター１体を選び、そのキャラクターのプレイヤーの手札に戻してもよい。";
    }
}
