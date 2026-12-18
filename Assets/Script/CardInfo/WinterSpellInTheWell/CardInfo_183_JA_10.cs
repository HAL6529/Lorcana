using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_183_JA_10 : CardInfo
{
    public CardInfo_183_JA_10()
    {
        this.cardNo = "183_JA_10";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "レキシントン";
        this.cardName2 = "小柄なやつ";
        this.power = 4;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.LeonardoGiammichele;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Gargoyle };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Alert };
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.Gargoyles;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "警戒（このキャラクターは回避を持つかのようにチャレンジできる。）\r\n 【昼は石像】あなたの手札が３枚以上あるなら、このキャラクターはレディしない。";
    }
}
