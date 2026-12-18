using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_185_JA_04 : CardInfo
{
    public CardInfo_185_JA_04()
    {
        this.cardNo = "185_JA_04";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "魔法のほうき";
        this.cardName2 = "空飛ぶ清掃係";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AlibethZermeno;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Broom};
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Fantasia;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【今日だけ羽ぼうき】あなたのターンの間、このキャラクターは回避を得る。（このキャラクターは回避を持つキャラクターにチャレンジできる。）";
    }
}
