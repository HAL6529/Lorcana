using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_061_JA_14 : CardInfo
{
    public CardInfo_061_JA_14()
    {
        this.cardNo = "061_JA_14";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ミムの魔術";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.RosaLaBarberaAndLivioCacciatore;
        this.classList = new List<EnumController.Class> ();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.TheSwordInTheStone;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "キャラクター１体を選び、そのキャラクターからダメージを３つまで、選んだ対戦相手のキャラクター１体に移動する。";
    }
}
