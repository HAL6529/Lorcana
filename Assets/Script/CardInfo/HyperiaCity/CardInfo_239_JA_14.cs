using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_239_JA_14 : CardInfo
{
    public CardInfo_239_JA_14()
    {
        this.cardNo = "239_JA_14";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ティアナ";
        this.cardName2 = "レストランの経営者";
        this.power = 1;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.PernilleOrum;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.ThePrincessAndTheFrog;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "変身５（５(インク)を支払うことであなたの《ティアナ》の上にこのカードをプレイしてもよい。）\r\n 【理想的な会場】このキャラクターをプレイしたとき、「カードを２枚引き、その後カードを１枚選んで捨てる。」をしてもよい。この方法であなたがロケーション・カードを捨てたなら、あなたの捨て札からそのロケーションをコストを支払わずにプレイしてもよい。";
    }
}
