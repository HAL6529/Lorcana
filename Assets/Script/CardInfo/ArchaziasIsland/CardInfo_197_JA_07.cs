using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_197_JA_07 : CardInfo
{
    public CardInfo_197_JA_07()
    {
        this.cardNo = "197_JA_07";
        this.inkCost = 4;
        this.availableInk = false;
        this.cardName1 = "アラジン";
        this.cardName2 = "研究者の助手";
        this.power = 2;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.YanoAndMilicaCelikovic;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【助けの手】このキャラクターがクエストするたび、コスト３以下の仲間・キャラクター１枚をコストを支払わずにプレイしてもよい。\r\n 【縁の下の力持ち】このキャラクターがエグザートしている間、あなたの仲間・キャラクターは +１(攻撃力)される。";
    }
}
