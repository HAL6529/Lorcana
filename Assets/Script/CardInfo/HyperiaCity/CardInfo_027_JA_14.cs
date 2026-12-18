using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_027_JA_14 : CardInfo
{
    public CardInfo_027_JA_14()
    {
        this.cardNo = "027_JA_14";
        this.inkCost = 5;
        this.availableInk = false;
        this.cardName1 = "マックスらしくないぞぉ～？";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AlanBatson;
        this.classList = new List<EnumController.Class> ();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "（コスト５以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n 対戦相手１人を選び、そのプレイヤーは手札を公開し、この方法で公開した、キャラクターではないすべてのカードを捨てる。";
    }
}
