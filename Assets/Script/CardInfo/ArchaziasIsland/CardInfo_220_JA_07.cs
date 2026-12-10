using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_220_JA_07 : CardInfo
{
    public CardInfo_220_JA_07()
    {
        this.cardNo = "220_JA_07";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "All Is Found";
        this.cardName2 = "魔法の川の子守唄";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.VivTanner;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.Frozen;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "（コスト５以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたの捨て札からカードを２枚までインクウェルにエグザートかつ裏向きで置く。（インクウェル・シンボルは必要とされない。）";
    }
}
