using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_135_JA_02 : CardInfo
{
    public CardInfo_135_JA_02()
    {
        this.cardNo = "135_JA_02";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "ピーターパンの短剣";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.LeonardoGiammichele;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.PeterPan;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "回避を持つあなたのキャラクターは+１(攻撃力)される。";
    }
}
