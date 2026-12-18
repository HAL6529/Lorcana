using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_166_JA_14 : CardInfo
{
    public CardInfo_166_JA_14()
    {
        this.cardNo = "166_JA_14";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "閃光ケミボール";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GrzegorzKrysinski;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.BigHero6;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【不安定化】(エグザード)，２(インク)：このアイテムを退場させる。\r\n 【きらめく炸裂】あなたのターンの間、このアイテムが退場したとき、インク・ドロップを１つ得てもよい。そうしたなら、キャラクター１体を選び、このターン、-２(攻撃力)する。（インク・ドロップを１つ取り除いて１(インク)を支払える。）";
    }
}
