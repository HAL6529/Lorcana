using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_222_JA_05 : CardInfo
{
    public CardInfo_222_JA_05()
    {
        this.cardNo = "222_JA_05";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "悪役お悩み相談会";
        this.cardName2 = "ヴィランズ支援センター";
        this.power = 2;
        this.toughness = 7;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.RachelElese;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.WreckItRalph;
        this.type = EnumController.Type.Location;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【今のままの自分でいいんだ】ここにいるヴィランズ・キャラクターは「(エグザード)，３(インク)：このキャラクターと同じ名前のキャラクター１枚をコストを支払わずにプレイする。」を得る。";
    }
}
