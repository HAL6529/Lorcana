using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_010_JA_04 : CardInfo
{
    public CardInfo_010_JA_04()
    {
        this.cardNo = "010_JA_04";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "ガストン";
        this.cardName2 = "卑劣な取引相手";
        this.power = 2;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.BrianKesinger;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Villain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.BeautyAndTheBeast;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【奸雄の勧誘】(エグザード)： このターン、あなたが次にキャラクターをプレイするコストの支払いは２(インク)減る。";
    }
}
