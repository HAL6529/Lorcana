using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_084_JA_05 : CardInfo
{
    public CardInfo_084_JA_05()
    {
        this.cardNo = "084_JA_05";
        this.inkCost = 7;
        this.availableInk = true;
        this.cardName1 = "クララベル";
        this.cardName2 = "軽やかなひづめの持ち主";
        this.power = 5;
        this.toughness = 6;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.JenniferParkAndLivioCacciatore;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift5 };
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "変身５（５(インク)を支払うことであなたの《クララベル》の上にこのカードをプレイしてもよい。）\r\n 【ステップを合わせて！】あなたのターン終了時、対戦相手１人を選び、そのプレイヤーの手札があなたより多いなら、あなたの手札が同じ数になるまでカードを引いてもよい。";
    }
}
