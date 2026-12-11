using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_016_JA_08 : CardInfo
{
    public CardInfo_016_JA_08()
    {
        this.cardNo = "016_JA_08";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "ダーリング・ディア";
        this.cardName2 = "最愛の妻";
        this.power = 4;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JakeMurphy;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.LadyAndTheTramp;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【かわいいわんちゃん】このキャラクターをプレイしたとき、キャラクター１体を選び、このターン、+２(ロア値)する。";
    }
}
