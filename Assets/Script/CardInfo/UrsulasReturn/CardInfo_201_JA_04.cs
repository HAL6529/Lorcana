using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_201_JA_04 : CardInfo
{
    public CardInfo_201_JA_04()
    {
        this.cardNo = "201_JA_04";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "皇軍の弓";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.YariLute;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【射程範囲内】(エグザード)，１(インク)： ヒーロー・キャラクター１体を選び、そのキャラクターはこのターン、果敢+２と回避を得る。（果敢+２を持つキャラクターはチャレンジしている間、+２(攻撃力)される。回避を持つキャラクターは回避を持つキャラクターにチャレンジできる。）";
    }
}
