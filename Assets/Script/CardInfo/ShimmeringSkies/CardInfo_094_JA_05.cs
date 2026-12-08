using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_094_JA_05 : CardInfo
{
    public CardInfo_094_JA_05()
    {
        this.cardNo = "094_JA_05";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "催眠下の推理";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.ElodieMondoloni;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.TheGreatMouseDetective;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "カードを３枚引き、その後手札２枚を好きな順番でデッキの一番上に置く。";
    }
}
