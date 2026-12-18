using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_194_JA_04 : CardInfo
{
    public CardInfo_194_JA_04()
    {
        this.cardNo = "194_JA_04";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ヤオ";
        this.cardName2 = "皇軍兵士";
        this.power = 2;
        this.toughness = 5;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MichelaCacciatoreAndGiuliaPriori;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Challenger2 };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "果敢+２（このキャラクターはチャレンジしている間、+２(攻撃力)される。）";
    }
}
