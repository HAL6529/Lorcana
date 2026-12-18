using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_001_JA_01 : CardInfo
{
    public CardInfo_001_JA_01()
    {
        this.cardNo = "001_JA_01";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "アリエル";
        this.cardName2 = "人間にはなれたけど";
        this.power = 3;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.MatthewRobertDavies;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Princess};
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.TheLittleMermaid;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【失われた歌声】このキャラクターは歌を歌うために(エグザード)できない。";
    }
}
