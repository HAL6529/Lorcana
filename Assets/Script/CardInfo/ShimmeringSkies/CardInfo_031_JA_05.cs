using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_031_JA_05 : CardInfo
{
    public CardInfo_031_JA_05()
    {
        this.cardNo = "031_JA_05";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "クイーン・センサーコア";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JuanDiegoLeon;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【高貴の象徴】 あなたのターン開始時、あなたの場にプリンセス/女王・キャラクターがいるなら、ロアを１つ得る。\r\n 【王族の捜索】(エグザード)，２(インク)： あなたのデッキの一番上のカードを公開する。それがプリンセス / 女王・キャラクター・カードなら、手札に加えてもよい。公開したカードが手札に加えられていないなら、デッキの一番上に置く。";
    }
}
