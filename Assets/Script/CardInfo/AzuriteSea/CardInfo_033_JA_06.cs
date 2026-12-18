using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_033_JA_06 : CardInfo
{
    public CardInfo_033_JA_06()
    {
        this.cardNo = "033_JA_06";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "スクランプ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.Kapik;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.LiloAndStitch;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【自分で作ったのよ】あなたのキャラクター１体をする：キャラクター１体を選び、あなたの次のターンの始めまで、-２(攻撃力)する。";
    }
}
