using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_001_JA_09 : CardInfo
{
    public CardInfo_001_JA_09()
    {
        this.cardNo = "001_JA_09";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "女王";
        this.cardName2 = "傲慢な支配者";
        this.power = 2;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.EriWelli;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Villain, EnumController.Class.Queen, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Support };
        this.expansion = EnumController.Expansion.Fabled_vol1;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "支援（このキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、このキャラクターの(攻撃力)をそれの(攻撃力)に加えてもよい。）\r\n 【王室の召命】あなたのターン開始時、プリンセス / 女王・キャラクター・カードを１枚選んで捨てることであなたの捨て札からキャラクター・カード１枚を手札に戻してもよい。";
    }
}
