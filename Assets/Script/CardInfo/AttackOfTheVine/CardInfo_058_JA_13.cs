using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_058_JA_13 : CardInfo
{
    public CardInfo_058_JA_13()
    {
        this.cardNo = "058_JA_13";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ピーター・パン";
        this.cardName2 = "おどけたイタズラ小僧";
        this.power = 1;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MariaDresden;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.PeterPan;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【そこでじっとしてな】このキャラクターをプレイしたとき、対戦相手のキャラクター１体を選び、そのキャラクターはそれのプレイヤーの次のターンの始めにレディしない。";
    }
}
