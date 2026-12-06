using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_038_JA_04 : CardInfo
{
    public CardInfo_038_JA_04()
    {
        this.cardNo = "038_JA_04";
        this.inkCost = 5;
        this.availableInk = false;
        this.cardName1 = "ブルーノ・マドリガル";
        this.cardName2 = "影から出てきた男";
        this.power = 4;
        this.toughness = 5;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AubreyArcher;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Madrigal };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【君のビジョンだ】このキャラクターをプレイしたとき、キャラクター１体を選び、そのキャラクターはこのターン、「このキャラクターがチャレンジ中に退場したとき、このカードをあなたの手札に戻してもよい。」を得る。";
    }
}
