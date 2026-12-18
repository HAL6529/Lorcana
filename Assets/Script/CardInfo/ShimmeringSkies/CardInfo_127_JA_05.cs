using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_127_JA_05 : CardInfo
{
    public CardInfo_127_JA_05()
    {
        this.cardNo = "127_JA_05";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "脱出";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.BrianKesinger;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.PeterPan;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "あなたのキャラクター１体を選び、１ダメージを与える。そのキャラクターはこのターン、突進を得て、+１(攻撃力)される。（突進を持つキャラクターはプレイされたターンにチャレンジできる。）";
    }
}
