using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_201_JA_12 : CardInfo
{
    public CardInfo_201_JA_12()
    {
        this.cardNo = "201_JA_12";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "シンドロームのリモコン";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.RicardoCariaAndPixSmith;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.TheIncredibles;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【ゼロ・ポイント・エネルギー】(エグザード)，２(インク)：キャラクター１体を選び、そのキャラクターはそれのプレイヤーの次のターンの間、チャレンジできない。\r\n 【機械学習】ロボット・キャラクター１体が退場するたび、あなたはこのアイテムを退場させることで「手札をすべて捨て、カードを２枚引く。」をしてもよい。";
    }
}
