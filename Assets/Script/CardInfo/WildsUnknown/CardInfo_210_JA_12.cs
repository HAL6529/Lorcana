using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_210_JA_12 : CardInfo
{
    public CardInfo_210_JA_12()
    {
        this.cardNo = "210_JA_12";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "先生";
        this.cardName2 = "スリスリするこびと";
        this.power = 3;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JuanDiegoLeon;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.SevenDwarfs };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Epic;
        this.cardText = "【知識の共有】このキャラクターをプレイしたとき、あなたの場にプリンセス・キャラクターか他の７人のこびと・キャラクターがいるなら、カードを１枚引く。";
    }
}
