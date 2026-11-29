using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_167_JA_01 : CardInfo
{
    public CardInfo_167_JA_01()
    {
        this.cardNo = "167_JA_01";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "運命の目";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.RonBaird;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Hercules;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【未来視】（エグザード）：キャラクター１体を選び、このターン、+１(ロア値)する。";
    }
}
