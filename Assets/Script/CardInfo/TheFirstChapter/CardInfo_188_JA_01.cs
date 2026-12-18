using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_188_JA_01 : CardInfo
{
    public CardInfo_188_JA_01()
    {
        this.cardNo = "188_JA_01";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "シンバ";
        this.cardName2 = "未来の王様";
        this.power = 1;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.NicholasKole;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Prince };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【ねえ知ってる？】このキャラクターをプレイしたとき、「カードを１枚引き、その後カードを１枚選んで捨てる。」をしてもよい。";
    }
}
