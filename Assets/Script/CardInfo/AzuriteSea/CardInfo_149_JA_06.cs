using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_149_JA_06 : CardInfo
{
    public CardInfo_149_JA_06()
    {
        this.cardNo = "149_JA_06";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ワサビ";
        this.cardName2 = "几帳面なエンジニア";
        this.power = 3;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.Taraneh;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Inventor };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.BigHero6;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【レーザーハンド炸裂だ！】このキャラクターをプレイしたとき、アイテム１つを選び、退場させてもよい。そのアイテムのプレイヤーはロアを１つ得る。\r\n 【高速の超反応】あなたのターンの間、このキャラクターは回避を得る。（このキャラクターは回避を持つキャラクターにチャレンジできる。）";
    }
}
