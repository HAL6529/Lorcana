using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_173_JA_10 : CardInfo
{
    public CardInfo_173_JA_10()
    {
        this.cardNo = "173_JA_10";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "ゴライアス";
        this.cardName2 = "一族のリーダー";
        this.power = 6;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.ValerioBuonfantino;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Gargoyle };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.Gargoyles;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "【日暮れから夜明けまで】各プレイヤーのターン終了時、そのプレイヤーの手札が２枚より多いなら、そのプレイヤーは手札が２枚になるまでカードを選んで捨てる。そのプレイヤーの手札が２枚より少ないなら、そのプレイヤーは手札が２枚になるまでカードを引く。\r\n 【昼は石像】あなたの手札が３枚以上あるなら、このキャラクターはレディしない。";
    }
}
