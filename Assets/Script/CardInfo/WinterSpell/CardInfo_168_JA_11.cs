using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_168_JA_11 : CardInfo
{
    public CardInfo_168_JA_11()
    {
        this.cardNo = "168_JA_11";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "ダークウィングのくつろぎチェア";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.DaniellePowers;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.DarkwingDuck;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【秘密の入口】このアイテムをプレイしたとき、あなたのデッキの一番上のカードをインクウェルにエグザートかつ裏向きで置いてもよい。\r\n 【いきなり大回転】(エグザード)，このアイテムを退場させる：キャラクター１体を選び、２ダメージまで取り除く。《ダークウィング・ダック》という名前のキャラクターが選ばれたなら、代わりに４ダメージまで取り除く。";
    }
}
