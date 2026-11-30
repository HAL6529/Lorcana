using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_210_JA_03 : CardInfo
{
    public CardInfo_210_JA_03()
    {
        this.cardNo = "210_JA_03";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "魔法使いの帽子";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JiahuiEvaGao;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.Fantasia;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【驚異の魔力】(エグザード)，１(インク)： カードの名前１つを指定し、その後あなたのデッキの一番上のカードを公開する。それが指定した名前のカードなら、手札に加える。そうでないなら、デッキの一番上に置く。";
    }
}
