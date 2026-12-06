using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_132_JA_04 : CardInfo
{
    public CardInfo_132_JA_04()
    {
        this.cardNo = "132_JA_04";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "円形の重り";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.DefneTozum;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【規律と強さ】(エグザード)，２(インク)： キャラクター１体を選び、このターン、+２(攻撃力)する。このターン、そのキャラクターが他のキャラクター１体にチャレンジするたび、カードを１枚引いてもよい。";
    }
}
