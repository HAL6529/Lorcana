using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_034_JA_02 : CardInfo
{
    public CardInfo_034_JA_02()
    {
        this.cardNo = "034_JA_02";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "ねぼすけのフルート";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AntoniaFlechsig;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.SleepingBeauty;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【ヘンな歌】(エグザード)： あなたがこのターンに歌をプレイしていたなら、ロアを１つ得る。";
    }
}
