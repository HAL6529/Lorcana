using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_124_JA_06 : CardInfo
{
    public CardInfo_124_JA_06()
    {
        this.cardNo = "124_JA_06";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "マウイ";
        this.cardName2 = "オレって半サメだろ？";
        this.power = 7;
        this.toughness = 5;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AlexandriaNeonakis;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Deity };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Evasive };
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "回避（このキャラクターには回避を持つキャラクターだけがチャレンジできる。）\r\n 【チイィィーフウゥゥー！】このキャラクターが他のキャラクター１体にチャレンジするたび、あなたの捨て札からアクション・カード１枚を手札に戻してもよい。\r\n 【伝統鮫海術】あなたがアクションをプレイするたび、ロアを１つ得る。";
    }
}
