using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_093_JA_02 : CardInfo
{
    public CardInfo_093_JA_02()
    {
        this.cardNo = "093_JA_02";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "女王";
        this.cardName2 = "みせかけの物売り";
        this.power = 2;
        this.toughness = 3;
        this.lore = 0;
        this.illustrator = EnumController.Illustrator.LeonardoGiammichele;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Villain, EnumController.Class.Queen};
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【これなら誰にもわかるまい】(エグザード)，キャラクター・カードを１枚選んで捨てる ： その捨てたキャラクターの(ロア値)と同じ数のロアを得る。";
    }
}
