using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_070_JA_06 : CardInfo
{
    public CardInfo_070_JA_06()
    {
        this.cardNo = "070_JA_06";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "ジャスミン";
        this.cardName2 = "高貴なる航海者";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.SedaCoskun;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【王女としての命令です】このキャラクターをプレイしたとき、以下から１つを選ぶ。\r\n ・ダメージを受けているキャラクター１体を選び、エグザートする。\r\n ・対戦相手のキャラクター１体を選び、そのキャラクターはそれのプレイヤーの次のターンの間、暴勇を得る。（暴勇を持つキャラクターはクエストできず、可能ならチャレンジする。）";
    }
}
