using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_037_JA_06 : CardInfo
{
    public CardInfo_037_JA_06()
    {
        this.cardNo = "037_JA_06";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "マダム・ミム";
        this.cardName2 = "小さくもなれる魔女";
        this.power = 0;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MoniekSchilder;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Villain, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Challenger1 };
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.TheSwordInTheStone;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "果敢+１（果敢+１を持つキャラクターはチャレンジしている間、+１(攻撃力)される。）\r\n 【ジム・ザバリム・ビンム！】あなたの他のキャラクターは果敢 +１を得る。";
    }
}
