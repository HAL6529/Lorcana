using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_051_JA_12 : CardInfo
{
    public CardInfo_051_JA_12()
    {
        this.cardNo = "051_JA_12";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "エリノア";
        this.cardName2 = "魔法で変わった女王";
        this.power = 3;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.IanMacDonald;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Queen };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Brave;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "果敢+２（このキャラクターはチャレンジしている間、+２(攻撃力)される。）";
    }
}
