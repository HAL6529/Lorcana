using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_066_JA_11 : CardInfo
{
    public CardInfo_066_JA_11()
    {
        this.cardNo = "066_JA_11";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "神秘のインクキャスター";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.LeonardoGiammichele;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【特殊召喚】(エグザード)，３(インク)：コスト５以下のキャラクター１枚をコストを支払わずにプレイする。そのキャラクターは突進を得る。あなたのターン終了時、それを退場させる。（突進を持つキャラクターはプレイされたターンにチャレンジできる。）";
    }
}
