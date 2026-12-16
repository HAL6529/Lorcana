using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_007_JA_14 : CardInfo
{
    public CardInfo_007_JA_14()
    {
        this.cardNo = "007_JA_14";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "プリヤ・マンガル";
        this.cardName2 = "ぐいぐいファン";
        this.power = 1;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AlibethZermeno;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.TurningRed;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【そこどいて！】このキャラクターをプレイしたとき、キャラクター１体を選び、あなたの次のターンの始めまで、-２(攻撃力)してもよい。";
    }
}
