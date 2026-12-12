using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_150_JA_12 : CardInfo
{
    public CardInfo_150_JA_12()
    {
        this.cardNo = "150_JA_12";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ジッパー";
        this.cardName2 = "ヘビー級の助っ人";
        this.power = 0;
        this.toughness = 6;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.MaxUlichney;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift2 };
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Chipmunk;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "変身２（２(インク)を支払うことであなたの《ジッパー》の上にこのカードをプレイしてもよい。）\r\n 【ブンブンブースター】このキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、このキャラクターの(意志力)をそれの(攻撃力)に加えてもよい。";
    }
}
