using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_137_JA_02 : CardInfo
{
    public CardInfo_137_JA_02()
    {
        this.cardNo = "137_JA_02";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "アリス";
        this.cardName2 = "大きくなっちゃった";
        this.power = 1;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AlicePisoni;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.AliceInWonderland;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "【いいつけ】あなたの他のキャラクターは支援を得る。（支援を持つキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、それの(攻撃力)を選んだキャラクターの(攻撃力)に加えてもよい。）\r\n 【私、何をしたの？】このキャラクターは１０以上である間、+４(ロア値)される。";
    }
}
