using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_166_JA_06 : CardInfo
{
    public CardInfo_166_JA_06()
    {
        this.cardNo = "166_JA_06";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ベイマックスのヘルスケアチップ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.RudyHill;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.BigHero6;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【１万パターンの治療法】(エグザード)：以下から１つを選ぶ。\r\n ・キャラクター１体を選び、１ダメージまで取り除く。\r\n ・あなたの場にロボット・キャラクターがいるなら、キャラクター１体を選び、３ダメージまで取り除く。";
    }
}
