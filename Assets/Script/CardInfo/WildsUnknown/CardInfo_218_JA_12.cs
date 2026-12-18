using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_218_JA_12 : CardInfo
{
    public CardInfo_218_JA_12()
    {
        this.cardNo = "218_JA_12";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "ブルーノ・マドリガル";
        this.cardName2 = "オアシスの占い師";
        this.power = 4;
        this.toughness = 5;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.CristianRomero;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Ally, EnumController.Class.Madrigal };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Epic;
        this.cardText = "【ビジョンを探して】あなたの各ターンに一度、あなたが自分のキャラクター１体から１ダメージ以上取り除くたび、あなたのデッキの上からカードを２枚見てもよい。そのうち１枚を手札に、もう１枚をデッキの一番下に置く。\r\n 【君は大丈夫だよ！】このキャラクターがクエストするたび、キャラクター１体を選び、すべてのダメージを取り除いてもよい。";
    }
}
