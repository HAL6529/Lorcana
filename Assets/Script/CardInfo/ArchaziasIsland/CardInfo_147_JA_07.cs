using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_147_JA_07 : CardInfo
{
    public CardInfo_147_JA_07()
    {
        this.cardNo = "147_JA_07";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "お客さんだ！";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.IsaiahMesq;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.AtlantisTheLostEmpire;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "あなたのキャラクター全員をレディする。それらのキャラクターはこのターン、暴勇を得る。（暴勇を持つキャラクターはクエストできず、可能ならチャレンジする。）";
    }
}
