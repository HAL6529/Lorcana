using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_043_JA_14 : CardInfo
{
    public CardInfo_043_JA_14()
    {
        this.cardNo = "043_JA_14";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ダンテ";
        this.cardName2 = "元気なノラ犬";
        this.power = 2;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AngelMoonlight;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.Coco;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【なんでもするよ！】このキャラクターをプレイしたとき、キャラクター１体を選び、そのキャラクターはこのターン、果敢+２を得る。（果敢+２を持つキャラクターはチャレンジしている間、+２(攻撃力)される。）";
    }
}
