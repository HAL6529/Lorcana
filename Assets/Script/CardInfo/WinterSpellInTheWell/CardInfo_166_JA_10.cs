using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_166_JA_10 : CardInfo
{
    public CardInfo_166_JA_10()
    {
        this.cardNo = "166_JA_10";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "法と秩序のバッジ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.SvetlozaraNikolova;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.Zootopia;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【街を守り、みんなを助ける】(エグザード)，１(インク)：キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、耐久+１と探偵・クラスを得る。（耐久+１を持つキャラクターに与えられるダメージは１減る。）";
    }
}
