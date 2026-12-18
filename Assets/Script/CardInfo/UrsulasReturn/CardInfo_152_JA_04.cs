using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_152_JA_04 : CardInfo
{
    public CardInfo_152_JA_04()
    {
        this.cardNo = "152_JA_04";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "フィリップ王子";
        this.cardName2 = "勇敢な防衛者";
        this.power = 1;
        this.toughness = 3;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.MikeParker;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Prince};
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Support };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.SleepingBeauty;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "支援（このキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、これの(攻撃力)をそれの(攻撃力)に加えてもよい。）\r\n 【最大の防御】あなたのキャラクター１体が支援で選ばれるたび、そのキャラクターはこのターン、耐久 +１を得る。（耐久 +１を持つキャラクターに与えられるダメージは１減る。）";
    }
}
