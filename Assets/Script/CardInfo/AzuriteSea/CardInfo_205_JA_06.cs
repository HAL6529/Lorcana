using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_205_JA_06 : CardInfo
{
    public CardInfo_205_JA_06()
    {
        this.cardNo = "205_JA_06";
        this.inkCost = 8;
        this.availableInk = false;
        this.cardName1 = "チップ＆デール";
        this.cardName2 = "リカバリー・レンジャーズ";
        this.power = 6;
        this.toughness = 6;
        this.lore = 3;
        this.illustrator = EnumController.Illustrator.JenniferPark;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift5 };
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.Chipmunk;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "変身５（５(インク)を支払うことであなたの《チップ》か《デール》の上にこのカードをプレイしてもよい。）\r\n （このキャラクターの名前は《チップ》でも《デール》でもある。）\r\n 【サーチ＆レスキュー】あなたのターンの間、あなたのインクウェルにカード１枚が置かれるたび、あなたの捨て札からキャラクター・カード１枚を手札に戻してもよい。";
    }
}
