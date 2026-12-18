using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_127_JA_02 : CardInfo
{
    public CardInfo_127_JA_02()
    {
        this.cardNo = "127_JA_02";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "ティガー";
        this.cardName2 = "世界にひとり";
        this.power = 3;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.P_GaylordAndL_Giammichele;
        this.classList = new List<EnumController.Class>() { EnumController.Class.DreamBorn, EnumController.Class.Tigger };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.WinnieThePooh;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【元気いっぱい】あなたがアクションをプレイするたび、このキャラクターはこのターン、+２(攻撃力)される。";
    }
}
