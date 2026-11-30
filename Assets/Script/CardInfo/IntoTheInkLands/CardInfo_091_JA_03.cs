using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_091_JA_03 : CardInfo
{
    public CardInfo_091_JA_03()
    {
        this.cardNo = "091_JA_03";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "アースラ";
        this.cardName2 = "七つの海の騙し屋";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MatthewRobertDavies;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Villain, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.TheLittleMermaid;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "【素敵な取り引き】このキャラクターが歌を歌うたび、その歌をあなたの捨て札からコストを支払わずにもう一度プレイしてもよい。そうしたなら、そのカードを捨て札に置く代わりにデッキの一番下に置く。";
    }
}
