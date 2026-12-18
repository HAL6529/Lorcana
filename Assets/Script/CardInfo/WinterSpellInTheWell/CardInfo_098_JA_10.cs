using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_098_JA_10 : CardInfo
{
    public CardInfo_098_JA_10()
    {
        this.cardNo = "098_JA_10";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "呪いの薬";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.NicolasKy;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.Hercules;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【秘められた怒り】(エグザード)，１(インク)：キャラクター１体を選び、ダメージを１つ置く。\r\n 【怒りの大暴走】(エグザード)，このアイテムを退場させる：ダメージを受けている対戦相手の各キャラクターはあなたの次のターンの始めまで、暴勇を得る。（暴勇を持つキャラクターはクエストできず、可能ならチャレンジする。）";
    }
}
