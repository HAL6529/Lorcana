using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_241_JA_13 : CardInfo
{
    public CardInfo_241_JA_13()
    {
        this.cardNo = "241_JA_13";
        this.inkCost = 8;
        this.availableInk = true;
        this.cardName1 = "ダッシュ・パー＆ヴァイオレット・パー";
        this.cardName2 = "スーパーキッズ";
        this.power = 5;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.RobDiSalvo;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Team, EnumController.Class.Super, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby, EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.ComboShift6, EnumController.KeywordAvility.Evasive, EnumController.KeywordAvility.Resist1 };
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.TheIncredibles;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "まとめて変身６（６(インク)を支払うことであなたの《ダッシュ・パー》か、《ヴァイオレット・パー》か、《ダッシュ・パー》と《ヴァイオレット・パー》両方の上にこのカードをプレイしてもよい。）\r\n 回避、耐久 +１ \r\n 【インクレディブル戦術】このキャラクターがクエストかチャレンジをするたび、これの下にあるカードと同じ数のカードを引く。";
    }
}
