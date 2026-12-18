using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_166_JA_02 : CardInfo
{
    public CardInfo_166_JA_02()
    {
        this.cardNo = "166_JA_02";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "ファングの弓矢";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AntoniaFlechsig;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.RayaAndTheLastDragon;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【慎重な狙い】(エグザード)，２(インク)： キャラクター１体を選び、このターン、-２(攻撃力)する。\r\n 【下がってて！】(エグザード) ，このアイテムを退場させる ： ドラゴン・キャラクター１体を選び、退場させる。";
    }
}
