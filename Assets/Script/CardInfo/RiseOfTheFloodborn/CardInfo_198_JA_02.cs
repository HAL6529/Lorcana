using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_198_JA_02 : CardInfo
{
    public CardInfo_198_JA_02()
    {
        this.cardNo = "198_JA_02";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "突撃!";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.HedvigH_S;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.RayaAndTheLastDragon;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "キャラクター１体を選び、そのキャラクターはこのターン、果敢+２と耐久+２を得る。（果敢+２を持つキャラクターはチャレンジしている間、+２(攻撃力)される。耐久+２を持つキャラクターに与えられるダメージは２減る。）";
    }
}
