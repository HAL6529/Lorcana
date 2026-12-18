using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_169_JA_01 : CardInfo
{
    public CardInfo_169_JA_01()
    {
        this.cardNo = "169_JA_01";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "魔法の黄金花";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.CoryGodbey;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Tangled;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【癒しの花粉】このアイテムを退場させる：キャラクター１体を選び、３ダメージまで取り除く。";
    }
}
