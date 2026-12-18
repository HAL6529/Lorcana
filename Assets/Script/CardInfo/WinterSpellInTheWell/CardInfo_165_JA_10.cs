using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_165_JA_10 : CardInfo
{
    public CardInfo_165_JA_10()
    {
        this.cardNo = "165_JA_10";
        this.inkCost = 6;
        this.availableInk = false;
        this.cardName1 = "コワすぎる光景";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MarianaMoreno;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "コスト３以下のキャラクター全員をそれらのキャラクターのプレイヤーのインクウェルにエグザートかつ裏向きで置く。";
    }
}
