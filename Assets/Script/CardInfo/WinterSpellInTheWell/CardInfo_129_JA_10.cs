using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_129_JA_10 : CardInfo
{
    public CardInfo_129_JA_10()
    {
        this.cardNo = "129_JA_10";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "さあいよいよオリンポスだ！";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.SimoneBuonfantino;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.Hercules;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "あなたの場に５(攻撃力)以上のキャラクターがいるなら、このアクションをプレイするコストの支払いは２(インク)減る。\r\n キャラクター１体を選び、レディする。そのキャラクターはこのターン、クエストできない。このターン、次にそれが他のキャラクター１体にチャレンジしたとき、ロアを１つ得る。";
    }
}
