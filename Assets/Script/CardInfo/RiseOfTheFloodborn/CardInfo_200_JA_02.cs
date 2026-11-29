using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_200_JA_02 : CardInfo
{
    public CardInfo_200_JA_02()
    {
        this.cardNo = "200_JA_02";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "一丁やろうぜ!";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.PabloHidalgoAndJeffMerghart;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.WreckItRalph;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "キャラクター１体を選び、そのキャラクターはこのターン、レディしているキャラクターにチャレンジできる。";
    }
}
