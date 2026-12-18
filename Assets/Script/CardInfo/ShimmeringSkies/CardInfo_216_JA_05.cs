using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_216_JA_05 : CardInfo
{
    public CardInfo_216_JA_05()
    {
        this.cardNo = "216_JA_05";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ラティガンのパーティー";
        this.cardName2 = "薄汚い裏部屋";
        this.power = 1;
        this.toughness = 7;
        this.lore = 0;
        this.illustrator = EnumController.Illustrator.RachelElese;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.TheGreatMouseDetective;
        this.type = EnumController.Type.Location;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【はみ出し者のどんちゃん騒ぎ】ここにダメージを受けているキャラクターがいる間、このロケーションは+２(ロア値)される。";
    }
}
