using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_075_JA_03 : CardInfo
{
    public CardInfo_075_JA_03()
    {
        this.cardNo = "075_JA_03";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ヘルガ・シンクレア";
        this.cardName2 = "殴り返す右腕";
        this.power = 2;
        this.toughness = 1;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.KasiaBrzezinska;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Villain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.AtlantisTheLostEmpire;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【悪く思わないで】このキャラクターがチャレンジされて退場したとき、チャレンジしたキャラクターを退場させる。";
    }
}
