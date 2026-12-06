using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_131_JA_04 : CardInfo
{
    public CardInfo_131_JA_04()
    {
        this.cardNo = "131_JA_04";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "帝国の布告";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.DevinYang;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【召集令】あなたのキャラクター１体が他のキャラクター１体にチャレンジするたび、このターン、あなたが次にキャラクターをプレイするコストの支払いは１(インク)減る。";
    }
}
