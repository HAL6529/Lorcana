using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_011_JA_12 : CardInfo
{
    public CardInfo_011_JA_12()
    {
        this.cardNo = "011_JA_12";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ハム";
        this.cardName2 = "ブタの貯金箱";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.EmilyAbeydeera;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Toy };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.ToyStory;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【小銭】(エグザード)：このターン、あなたが次にキャラクターをプレイするコストの支払いは１(インク)減る。";
    }
}
