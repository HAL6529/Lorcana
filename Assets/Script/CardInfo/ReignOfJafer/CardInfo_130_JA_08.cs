using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_130_JA_08 : CardInfo
{
    public CardInfo_130_JA_08()
    {
        this.cardNo = "130_JA_08";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "ムーシュー";
        this.cardName2 = "ベラベラしゃべる龍";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.KuyaJaypi;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Dragon };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【それじゃあ行ってみよー！】(エグザード)：キャラクター１体を選び、そのキャラクターはこのターン、突進を得る。（突進を持つキャラクターはプレイされたターンにチャレンジできる。）";
    }
}
