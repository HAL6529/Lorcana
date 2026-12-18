using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_158_JA_11 : CardInfo
{
    public CardInfo_158_JA_11()
    {
        this.cardNo = "158_JA_11";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ベル";
        this.cardName2 = "雪原の戦略家";
        this.power = 2;
        this.toughness = 3;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.MatthewRobertDavies;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.BeautyAndTheBeast;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【冬の備え】あなたのキャラクター１体が退場するたび、あなたの捨て札からそのカードをインクウェルにエグザートかつ裏向きで置いてもよい。";
    }
}
