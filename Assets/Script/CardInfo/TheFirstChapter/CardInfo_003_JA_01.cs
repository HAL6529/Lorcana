using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_003_JA_01 : CardInfo
{
    public CardInfo_003_JA_01()
    {
        this.cardNo = "003_JA_01";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "シンデレラ";
        this.cardName2 = "忘れない優しさ";
        this.power = 2;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.JavierSalas;
        this.classList = new List<EnumController.Class> { EnumController.Class.Hero, EnumController.Class.Princess, EnumController.Class.StoryBorn };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Singer5 };
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Cinderella;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "歌声５（このキャラクターは歌を歌う際にコスト５として扱う。）\r\n【すてきな夢】(エグザード)：プリンセス・キャラクター１体を選び、３ダメージまで取り除く。";

    }
}
