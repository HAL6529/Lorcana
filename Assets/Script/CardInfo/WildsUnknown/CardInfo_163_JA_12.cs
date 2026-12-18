using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_163_JA_12 : CardInfo
{
    public CardInfo_163_JA_12()
    {
        this.cardNo = "163_JA_12";
        this.inkCost = 5;
        this.availableInk = false;
        this.cardName1 = "WHAT ELSE CAN I DO?";
        this.cardName2 = "本当のわたし";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JenniferPark;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト５以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのデッキの上からカードを２枚見る。そのうち１枚を手札に、もう１枚をエグザートかつ裏向きでインクウェルに置く。この歌をキャラクターが歌っていたなら、あなたのキャラクター全員はあなたの次のターンの始めまで、魔除を得る。（対戦相手はチャレンジ以外で魔除を持つあなたのキャラクターを選べない。）";
    }
}
