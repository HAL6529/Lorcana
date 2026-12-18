using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_037_JA_07 : CardInfo
{
    public CardInfo_037_JA_07()
    {
        this.cardNo = "037_JA_07";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "ペパ・マドリガル";
        this.cardName2 = "おセンチおばさん";
        this.power = 2;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.ValentinaGraziuso;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Madrigal };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【青空ぁ～青空ぁ～】あなたのキャラクターが１体以上歌を歌うたび、ロアを１つ得る。";
    }
}
