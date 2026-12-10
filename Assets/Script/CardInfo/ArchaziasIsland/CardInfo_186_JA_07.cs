using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_186_JA_07 : CardInfo
{
    public CardInfo_186_JA_07()
    {
        this.cardNo = "186_JA_07";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "ラーヤ";
        this.cardName2 = "導きを求めし者";
        this.power = 1;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.MaxineVee;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Princess};
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.RayaAndTheLastDragon;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【大いなる目的】あなたのターンの間、あなたのインクウェルにカード１枚が置かれるたび、このキャラクターはあなたの次のターンの始めまで、耐久+１を得る。（耐久+１を持つキャラクターに与えられるダメージは１減る。）";
    }
}
