using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_166_JA_12 : CardInfo
{
    public CardInfo_166_JA_12()
    {
        this.cardNo = "166_JA_12";
        this.inkCost = 1;
        this.availableInk = false;
        this.cardName1 = "フリエッタのアレパ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.CristianRomero;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【風味豊かな癒し】あなたのターン開始時、あなたの場にマドリガル家・キャラクターがいるなら、キャラクター１体を選び、２ダメージまで取り除く。\r\n 【これが秘訣よ】(エグザード)：このターンにあなたがキャラクターからダメージを取り除いていたなら、ロアを１つ得る。";
    }
}
