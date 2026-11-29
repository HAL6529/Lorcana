using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_131_JA_02 : CardInfo
{
    public CardInfo_131_JA_02()
    {
        this.cardNo = "131_JA_02";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "最高に悪魔的な陰謀";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.CarlosRuiz;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.TheGreatMouseDetective;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのヴィランズ・キャラクター１体を選び、退場させることでキャラクター１体を選び、退場させる。";
    }
}
