using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_053_JA_12 : CardInfo
{
    public CardInfo_053_JA_12()
    {
        this.cardNo = "053_JA_12";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ミラージュ";
        this.cardName2 = "スーパーヒーローのスカウト";
        this.power = 3;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.LadyShalirin;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.TheIncredibles;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【業務契約】このキャラクターをプレイしたとき、あなたの場にヒーロー/スーパー・キャラクターがいるなら、カードを１枚引いてもよい。";
    }
}
