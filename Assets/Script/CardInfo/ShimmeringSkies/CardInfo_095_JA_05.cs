using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_095_JA_05 : CardInfo
{
    public CardInfo_095_JA_05()
    {
        this.cardNo = "095_JA_05";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "夜の遠吠え症候群";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AntoneCouttolenc;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Zootopia;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "カードを１枚引く。キャラクター１体を選び、そのキャラクターはそれのプレイヤーの次のターンの間、暴勇を得る。（暴勇を持つキャラクターはクエストできず、可能ならチャレンジする。）";
    }
}
