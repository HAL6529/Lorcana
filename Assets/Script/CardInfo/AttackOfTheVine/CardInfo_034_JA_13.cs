using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_034_JA_13 : CardInfo
{
    public CardInfo_034_JA_13()
    {
        this.cardNo = "034_JA_13";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "親友たち、アッセンブル！";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.MattChapman;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.TurningRed;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "あなたのデッキの上からカードを４枚見る。キャラクター・カードを１枚公開し手札に加えてもよい。残りを好きな順番でデッキの一番下に置く。";
    }
}
