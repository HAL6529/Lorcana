using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_065_JA_02 : CardInfo
{
    public CardInfo_065_JA_02()
    {
        this.cardNo = "065_JA_02";
        this.inkCost = 4;
        this.availableInk = false;
        this.cardName1 = "破れない契約";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.KasiaBrzezinska;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.TheLittleMermaid;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【永遠に従います】(エグザード)，あなたのキャラクター１体を(エグザード)する ： キャラクター１体を選び、エグザートする。";
    }
}
