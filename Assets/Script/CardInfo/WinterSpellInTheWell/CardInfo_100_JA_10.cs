using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_100_JA_10 : CardInfo
{
    public CardInfo_100_JA_10()
    {
        this.cardNo = "100_JA_10";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "謎めいたインクキャスター";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.RizalBadar;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【なせばロア】(エグザード)：このターンにあなたがカードを２枚以上プレイしていたなら、ロアを１つ得る。";
    }
}
