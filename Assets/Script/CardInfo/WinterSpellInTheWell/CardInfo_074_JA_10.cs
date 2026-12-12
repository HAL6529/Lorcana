using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_074_JA_10 : CardInfo
{
    public CardInfo_074_JA_10()
    {
        this.cardNo = "074_JA_10";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "フィニック";
        this.cardName2 = "恐怖のおチビちゃん";
        this.power = 1;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MarioOscarGabriele;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.Zootopia;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【逃げまどいな！】このキャラクターをプレイしたとき、２(インク)を支払うことで対戦相手の２(攻撃力)以下のキャラクター１体を選び、そのキャラクターのプレイヤーの手札に戻してもよい。";
    }
}
