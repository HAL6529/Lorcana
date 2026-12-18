using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_174_JA_07 : CardInfo
{
    public CardInfo_174_JA_07()
    {
        this.cardNo = "174_JA_07";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ジェデダイア・ファーンズワース";
        this.cardName2 = "探検隊のコック";
        this.power = 3;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.PixSmith;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Support };
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.AtlantisTheLostEmpire;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "支援（このキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、これの(攻撃力)をそれの(攻撃力)に加えてもよい。）\r\n 【4つの食品群ならちゃんと揃ってらあ！】このキャラクターをプレイしたとき、キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、耐久 +１を得る。（耐久 +１を持つキャラクターに与えられるダメージは１減る。）";
    }
}
