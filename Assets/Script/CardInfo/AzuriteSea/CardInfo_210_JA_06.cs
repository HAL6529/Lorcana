using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_210_JA_06 : CardInfo
{
    public CardInfo_210_JA_06()
    {
        this.cardNo = "210_JA_06";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "マレフィセントの杖";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.LauraDePascale;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.SleepingBeauty;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【下がれ愚か者めが！】対戦相手の、キャラクター１体、アイテム１つまたはロケーション１つが場からそのプレイヤーの手札に戻るたび、ロアを１つ得る。";
    }
}
