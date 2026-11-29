using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_002_JA_01 : CardInfo
{
    public CardInfo_002_JA_01()
    {
        this.cardNo = "002_JA_01";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "アリエル";
        this.cardName2 = "麗しい歌姫";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AlicePisoni;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Princess};
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Singer5 };
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.TheLittleMermaid;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "歌声５（このキャラクターは歌を歌う際にコスト５として扱う。）\r\n【末っ子の初登場！】このキャラクターをプレイしたとき、あなたのデッキの上からカードを４枚見る。歌・カードを１枚公開し手札に加えてもよい。残りを好きな順番でデッキの一番下に置く";
    }
}
