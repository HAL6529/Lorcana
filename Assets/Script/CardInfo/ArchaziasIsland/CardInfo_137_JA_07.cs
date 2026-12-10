using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_137_JA_07 : CardInfo
{
    public CardInfo_137_JA_07()
    {
        this.cardNo = "137_JA_07";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "ムーシュー";
        this.cardName2 = "偉大なる龍";
        this.power = 4;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.TomBancroft;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Dragon };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby, EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【恐ろしそう？迫力ある？】あなたのキャラクター１体がチャレンジするたび、そのキャラクターはそのチャレンジの間、耐久+２を得る。（耐久+２を持つキャラクターに与えられるダメージは２減る。）\r\n 【一族の守り神】あなたのターンの間、あなたのキャラクター１体がチャレンジ中に他のキャラクター１体を退場させるたび、ロアを２つ得る。";
    }
}
