using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_134_JA_06 : CardInfo
{
    public CardInfo_134_JA_06()
    {
        this.cardNo = "134_JA_06";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "トランプ兵のヤリ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.KristenKaluba;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.AliceInWonderland;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【スペっど切れる鋭さ】ダメージを受けているあなたのキャラクターは+１(攻撃力)される。";
    }
}
