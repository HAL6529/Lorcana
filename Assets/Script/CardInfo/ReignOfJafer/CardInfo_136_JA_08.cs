using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_136_JA_08 : CardInfo
{
    public CardInfo_136_JA_08()
    {
        this.cardNo = "136_JA_08";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ティンカー・ベル";
        this.cardName2 = "かまってちゃんな妖精";
        this.power = 1;
        this.toughness = 1;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AmberKommavongsa;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Fairy };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Evasive };
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.PeterPan;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "回避（このキャラクターには回避を持つキャラクターだけがチャレンジできる。）\r\n 【こっち！】あなたが５(攻撃力)以上のキャラクターをプレイするたび、そのキャラクターをエグザートすることでロアを２つ得てもよい。";
    }
}
