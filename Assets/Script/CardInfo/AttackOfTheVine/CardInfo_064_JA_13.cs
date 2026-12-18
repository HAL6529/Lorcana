using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_064_JA_13 : CardInfo
{
    public CardInfo_064_JA_13()
    {
        this.cardNo = "064_JA_13";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ほーら見てよドカーン！";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AmandaDuarte;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n キャラクター１体を選び、そのキャラクターはこのターン、突進と果敢 +２を得る。（突進を持つキャラクターはプレイされたターンにチャレンジできる。果敢 +２を持つキャラクターはチャレンジしている間、+２(攻撃力)される。）";
    }
}
