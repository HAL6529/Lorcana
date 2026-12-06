using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_168_JA_04 : CardInfo
{
    public CardInfo_168_JA_04()
    {
        this.cardNo = "168_JA_04";
        this.inkCost = 1;
        this.availableInk = false;
        this.cardName1 = "アイスブロック";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GrzegorzKrysinski;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Frozen;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【さむい労働】(エグザード)：キャラクター１体を選び、このターン、-１(攻撃力)する。";
    }
}
