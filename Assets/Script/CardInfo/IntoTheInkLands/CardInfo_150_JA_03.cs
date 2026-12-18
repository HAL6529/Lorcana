using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_150_JA_03 : CardInfo
{
    public CardInfo_150_JA_03()
    {
        this.cardNo = "150_JA_03";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "マリアン姫";
        this.cardName2 = "夢見るお年頃";
        this.power = 4;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.JennaGray;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.RobinHood;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【高貴なお姫様】このキャラクターをプレイしたとき、キャラクター１体を選び、このターン、-２(攻撃力)する。";
    }
}
