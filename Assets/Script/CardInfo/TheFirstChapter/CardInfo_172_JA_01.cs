using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_172_JA_01 : CardInfo
{
    public CardInfo_172_JA_01()
    {
        this.cardNo = "172_JA_01";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "野獣";
        this.cardName2 = "傷心の頑固者";
        this.power = 4;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.Cookie;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Prince };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.BeautyAndTheBeast;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【かんしゃく】このキャラクターをプレイしたとき、アイテム１つを選び、退場させてもよい。";
    }
}
