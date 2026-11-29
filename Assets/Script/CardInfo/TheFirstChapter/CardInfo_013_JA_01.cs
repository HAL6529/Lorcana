using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_013_JA_01 : CardInfo
{
    public CardInfo_013_JA_01()
    {
        this.cardNo = "013_JA_01";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ミニーマウス";
        this.cardName2 = "愛されプリンセス";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.KendallHale;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "";
    }
}
