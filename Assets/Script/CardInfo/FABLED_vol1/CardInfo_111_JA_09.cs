using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_111_JA_09 : CardInfo
{
    public CardInfo_111_JA_09()
    {
        this.cardNo = "111_JA_09";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "ミッキーマウス";
        this.cardName2 = "ブレイブ・リトル・プリンス";
        this.power = 2;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.CristianRomero;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Prince };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift5, EnumController.KeywordAvility.Evasive };
        this.expansion = EnumController.Expansion.Fabled_vol1;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "変身５（５(インク)を支払うことであなたの《ミッキーマウス》の上にこのカードをプレイしてもよい。）\r\n 回避（このキャラクターには回避を持つキャラクターだけがチャレンジできる。）\r\n 【戴冠の栄誉】このキャラクターは下にカードがある間、+３(攻撃力)と +３(意志力)と +３(ロア値)される。";
    }
}
