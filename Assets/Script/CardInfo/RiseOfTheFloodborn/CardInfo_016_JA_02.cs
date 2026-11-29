using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_016_JA_02 : CardInfo
{
    public CardInfo_016_JA_02()
    {
        this.cardNo = "016_JA_02";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ムーラン";
        this.cardName2 = "水鏡に移る姿";
        this.power = 3;
        this.toughness = 3;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.LissetteCarrera;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Shift2 };
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "変身２（２(インク)を支払うことでこのカードをあなたの《ムーラン》の上にプレイしてもよい。）\r\n 【ご先祖様に名誉を】このキャラクターがクエストするたび、あなたのデッキの一番上のカードを公開してもよい。それが歌・カードなら、コストを支払わずにプレイしてもよい。公開したカードがプレイされていないなら、デッキの一番上に置く。";
    }
}
