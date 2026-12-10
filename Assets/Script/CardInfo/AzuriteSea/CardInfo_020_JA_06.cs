using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_020_JA_06 : CardInfo
{
    public CardInfo_020_JA_06()
    {
        this.cardNo = "020_JA_06";
        this.inkCost = 5;
        this.availableInk = false;
        this.cardName1 = "シンバ";
        this.cardName2 = "気高き群れの守護者";
        this.power = 4;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.KendallHale;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Prince };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift3 };
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "変身３（３(インク)を支払うことであなたの《シンバ》の上にこのカードをプレイしてもよい。）\r\n 【釣り合いの理解】あなたのターン終了時、このキャラクターがエグザートしているなら、あなたの他のキャラクター全員をレディしてもよい。";
    }
}
