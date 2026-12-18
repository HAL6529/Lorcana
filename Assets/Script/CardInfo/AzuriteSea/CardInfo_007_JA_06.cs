using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_007_JA_06 : CardInfo
{
    public CardInfo_007_JA_06()
    {
        this.cardNo = "007_JA_06";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "デール";
        this.cardName2 = "まさかの友";
        this.power = 3;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.RonBaird;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.Chipmunk;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【チップの相棒】あなたの場に《チップ》という名前のキャラクターがいないかぎり、このキャラクターはエグザートで場に出る。";
    }
}
