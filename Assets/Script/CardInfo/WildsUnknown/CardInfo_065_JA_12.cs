using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_065_JA_12 : CardInfo
{
    public CardInfo_065_JA_12()
    {
        this.cardNo = "065_JA_12";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "ビクビクするな";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.EmilyAbeydeera;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "あなたのデッキからプリンセス・キャラクター・カード１枚を探してプレイヤー全員に公開し、手札に加える。その後、デッキをシャッフルする。あなたの場に７人のこびと・キャラクターが２体以上いるなら、カードを２枚引き、ロアを２つ得る。";
    }
}
