using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_166_JA_05 : CardInfo
{
    public CardInfo_166_JA_05()
    {
        this.cardNo = "166_JA_05";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "バジルの虫眼鏡";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.McKayAnderson;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.TheGreatMouseDetective;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【隠された真実を探せ】(エグザード)，２(インク)： あなたのデッキの上からカードを３枚見る。アイテム・カードを１枚公開し手札に加えてもよい。残りを好きな順番でデッキの一番下に置く。";
    }
}
