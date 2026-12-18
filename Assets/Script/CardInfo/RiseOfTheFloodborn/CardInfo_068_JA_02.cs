using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_068_JA_02 : CardInfo
{
    public CardInfo_068_JA_02()
    {
        this.cardNo = "068_JA_02";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "魔法使いの呪文書";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JulieVu;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.Fantasia;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【知識】(エグザード)，１(インク)： ロアを１つ得る。";
    }
}
