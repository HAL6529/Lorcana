using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_166_JA_11 : CardInfo
{
    public CardInfo_166_JA_11()
    {
        this.cardNo = "166_JA_11";
        this.inkCost = 1;
        this.availableInk = false;
        this.cardName1 = "青い煙玉";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.HanaAugustine;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.DarkwingDuck;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【劇的な登場】あなたの場に《ダークウィング・ダック》という名前のキャラクターがいるなら、このアイテムをプレイするコストの支払いは１(インク)減る。\r\n 【謎めいた煙】(エグザード)，１(インク)，このアイテムを退場させる：キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、魔除を得る。（対戦相手はチャレンジ以外で魔除を持つあなたのキャラクターを選べない。）";
    }
}
