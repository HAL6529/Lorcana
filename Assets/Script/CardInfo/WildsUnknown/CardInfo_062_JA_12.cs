using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_062_JA_12 : CardInfo
{
    public CardInfo_062_JA_12()
    {
        this.cardNo = "062_JA_12";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "ルイーサ・マドリガル";
        this.cardName2 = "力自慢";
        this.power = 0;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.NataliaTrykowska;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Madrigal };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Challenger2 };
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "果敢+２（このキャラクターはチャレンジしている間、+２(攻撃力)される。）";
    }
}
