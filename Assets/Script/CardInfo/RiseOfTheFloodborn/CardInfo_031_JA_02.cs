using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_031_JA_02 : CardInfo
{
    public CardInfo_031_JA_02()
    {
        this.cardNo = "031_JA_02";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "WORLD'S GREATEST CRIMINAL MIND";
        this.cardName2 = "世界一の大悪党";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GiuliaRiva;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.TheGreatMouseDetective;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n ５(攻撃力)以上のキャラクター１体を選び、退場させる。 ";
    }
}
