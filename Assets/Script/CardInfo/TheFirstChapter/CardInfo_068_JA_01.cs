using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_068_JA_01 : CardInfo
{
    public CardInfo_068_JA_01()
    {
        this.cardNo = "068_JA_01";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "白うさぎの懐中時計";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.KamilMurzyn;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.AliceInWonderland;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【遅れちまった！】(エグザード)，１(インク)：キャラクター１体を選び、そのキャラクターはこのターン、突進を得る。（突進を持つキャラクターはプレイされたターンにチャレンジできる。）";
    }
}
