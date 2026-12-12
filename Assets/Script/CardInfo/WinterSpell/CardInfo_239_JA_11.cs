using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_239_JA_11 : CardInfo
{
    public CardInfo_239_JA_11()
    {
        this.cardNo = "239_JA_11";
        this.inkCost = 7;
        this.availableInk = true;
        this.cardName1 = "ダークウィング・ダック";
        this.cardName2 = "プレッシャーにもクールな硬すぎアイスのような男！";
        this.power = 6;
        this.toughness = 8;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.KeiYotsuba;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Super, EnumController.Class.Hero, EnumController.Class.Detective };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift5 };
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.DarkwingDuck;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "変身５（５(インク)を支払うことであなたの《ダークウィング・ダック》の上にこのカードをプレイしてもよい。）\r\n 【こいつを食らえ！】あなたのターンの間、アイテム１つが退場するたび、あなたは１(インク)を支払うことでキャラクター１体を選び、２ダメージを与えてもよい。\r\n 【悪党どもよ、用心しろ！】このキャラクターはレディしているヴィランズ・キャラクターにチャレンジできる。";
    }
}
