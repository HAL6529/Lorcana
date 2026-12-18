using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_038_JA_12 : CardInfo
{
    public CardInfo_038_JA_12()
    {
        this.cardNo = "038_JA_12";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "おとぼけ";
        this.cardName2 = "キョロキョロするこびと";
        this.power = 3;
        this.toughness = 8;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.JuanDiegoLeon;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.SevenDwarfs };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【だんまり屋】このキャラクターは歌を歌うために(エグザード)できない。\r\n 【遠くからのメロディ】あなたの各ターンに一度、あなたが歌をプレイするたび、このキャラクターはこのターン、+１(ロア値)される。";
    }
}
