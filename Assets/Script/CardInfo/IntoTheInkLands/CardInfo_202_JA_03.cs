using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_202_JA_03 : CardInfo
{
    public CardInfo_202_JA_03()
    {
        this.cardNo = "202_JA_03";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "マウイの流刑島";
        this.cardName2 = "隠された島";
        this.power = 1;
        this.toughness = 5;
        this.lore = 0;
        this.illustrator = EnumController.Illustrator.JeremyAdams;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Location;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【隔絶】ここにいるキャラクターは耐久+１を得る。（耐久+１を持つキャラクターに与えられるダメージは１減る。）";
    }
}
