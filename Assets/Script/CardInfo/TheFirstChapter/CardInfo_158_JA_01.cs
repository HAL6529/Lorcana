using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_158_JA_01 : CardInfo
{
    public CardInfo_158_JA_01()
    {
        this.cardNo = "158_JA_01";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "スカー";
        this.cardName2 = "黒幕";
        this.power = 5;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.BillRobinson;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Villain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【腹黒い計画】このキャラクターをプレイしたとき、対戦相手のキャラクター１体を選び、このターン、-５(攻撃力)する。";
    }
}
