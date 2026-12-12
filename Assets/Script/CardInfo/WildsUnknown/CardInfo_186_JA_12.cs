using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_186_JA_12 : CardInfo
{
    public CardInfo_186_JA_12()
    {
        this.cardNo = "186_JA_12";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "ディンウォール卿";
        this.cardName2 = "頑固親父";
        this.power = 5;
        this.toughness = 6;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JaredMathews;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Brave;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【よし、やっちまえ！】このキャラクターをエグザートで場に出す：キャラクター１体を選び、そのキャラクターはこのターン、果敢+３を得る。（この能力はこのキャラクターをプレイする際に使用できる。）";
    }
}
