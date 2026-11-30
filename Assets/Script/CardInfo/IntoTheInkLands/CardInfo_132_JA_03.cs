using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_132_JA_03 : CardInfo
{
    public CardInfo_132_JA_03()
    {
        this.cardNo = "132_JA_03";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "マウイの釣り針";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.PeterBrockhammer;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【マウイタイム！】あなたの場に《マウイ》という名前のキャラクターがいるなら、このアイテムの“変幻自在”という能力をコストを支払わずに使用してもよい。\r\n 【変幻自在】(エグザード)，２(インク)： 以下から１つを選ぶ。\r\n ・キャラクター１体を選び、このターン、+３(攻撃力)する。\r\n ・キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、回避を得る。（回避を持つキャラクターには回避を持つキャラクターだけがチャレンジできる。）";
    }
}
