using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_162_JA_03 : CardInfo
{
    public CardInfo_162_JA_03()
    {
        this.cardNo = "162_JA_03";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "修理";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.DennyMinonne;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.AtlantisTheLostEmpire;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "あなたのロケーション１つかキャラクター１体を選び、３ダメージまで取り除く。";
    }
}
