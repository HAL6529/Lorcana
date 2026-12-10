using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_074_JA_07 : CardInfo
{
    public CardInfo_074_JA_07()
    {
        this.cardNo = "074_JA_07";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "女王";
        this.cardName2 = "妬み深い美女";
        this.power = 4;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MaliaEwart;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Villain, EnumController.Class.Queen, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "【ただのリンゴじゃあない】(エグザード)：対戦相手１人を選び、そのプレイヤーの捨て札からカード３枚を選び、好きな順番でそのプレイヤーのデッキの一番下に置くことでロアを３つ得る。この方法でプリンセス・カードが移動したなら、代わりにロアを４つ得る。";
    }
}
