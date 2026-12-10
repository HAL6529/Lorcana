using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_208_JA_07 : CardInfo
{
    public CardInfo_208_JA_07()
    {
        this.cardNo = "208_JA_07";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "ガラスの靴";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AnnaStosik;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.Cinderella;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【完璧な一足】《ガラスの靴》はデッキに２枚までしか入れられない。\r\n 【国中の娘に試させよ】このアイテムを退場させる，あなたのプリンス・キャラクター１体を(エグザード)する ： あなたのデッキからプリンセス・キャラクター・カード１枚を探してプレイヤー全員に公開する。それを手札に加え、デッキをシャッフルする。";
    }
}
