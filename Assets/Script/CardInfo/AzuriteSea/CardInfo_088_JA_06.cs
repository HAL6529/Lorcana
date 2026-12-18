using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_088_JA_06 : CardInfo
{
    public CardInfo_088_JA_06()
    {
        this.cardNo = "088_JA_06";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ガゼル";
        this.cardName2 = "最高の歌姫で天使";
        this.power = 1;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.WouterBruneel;
        this.classList = new List<EnumController.Class>() { EnumController.Class.DreamBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Zootopia;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【キレッキレのダンスね】このキャラクターをプレイしたとき、キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、回避を得る。（回避を持つキャラクターには回避を持つキャラクターだけがチャレンジできる。）";
    }
}
