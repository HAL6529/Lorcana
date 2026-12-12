using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_183_JA_12 : CardInfo
{
    public CardInfo_183_JA_12()
    {
        this.cardNo = "183_JA_12";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ラット・カポネ";
        this.cardName2 = "ネズミのギャングスター";
        this.power = 2;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.GraceTran;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Villain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Chipmunk;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【黙れ！】このキャラクターは１ダメージも受けていない間、+３(攻撃力)される。";
    }
}
