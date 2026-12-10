using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_167_JA_06 : CardInfo
{
    public CardInfo_167_JA_06()
    {
        this.cardNo = "167_JA_06";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "マイクロボット";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.StefanoSpagnuolo;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.BigHero6;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【無限の活用法】 《マイクロボット》はデッキに好きな枚数入れられる。\r\n 【画期的な技術】このアイテムをプレイしたとき、キャラクター１体を選び、このターン、あなたの場の《マイクロボット》という名前のアイテムと同じ数だけ -１(攻撃力)する。";
    }
}
