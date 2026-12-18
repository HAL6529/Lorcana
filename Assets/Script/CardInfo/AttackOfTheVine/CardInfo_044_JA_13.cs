using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_044_JA_13 : CardInfo
{
    public CardInfo_044_JA_13()
    {
        this.cardNo = "044_JA_13";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "メイ・リー";
        this.cardName2 = "面従腹獣";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.OggyChristiansson;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.RedPanda };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.TurningRed;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【目覚めた自信】あなたがこのキャラクターの上にキャラクターを変身させたとき、これはあなたの次のターンの始めまで、回避を得る。（回避を持つキャラクターには回避を持つキャラクターのみがチャレンジできる。）";
    }
}
