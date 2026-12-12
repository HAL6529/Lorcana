using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_202_JA_11 : CardInfo
{
    public CardInfo_202_JA_11()
    {
        this.cardNo = "202_JA_11";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "サンダークワック";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JakeMurphy;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.DarkwingDuck;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【自警の正義】対戦相手のキャラクターはヴィランズ・クラスを得る。\r\n 【街を見守る正義の目】(エグザード)：このターンにキャラクターがチャレンジ中に退場していたなら、あなたはロアを１つ得る。";
    }
}
