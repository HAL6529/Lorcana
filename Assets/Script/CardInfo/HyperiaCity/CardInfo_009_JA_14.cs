using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_009_JA_14 : CardInfo
{
    public CardInfo_009_JA_14()
    {
        this.cardNo = "009_JA_14";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "ジュディ・ホップス";
        this.cardName2 = "お助け警官";
        this.power = 2;
        this.toughness = 1;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JenniferPark;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Detective };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.Zootopia;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【救護活動】このキャラクターをプレイしたとき、キャラクター１体を選び、２ダメージまで取り除く。";
    }
}
