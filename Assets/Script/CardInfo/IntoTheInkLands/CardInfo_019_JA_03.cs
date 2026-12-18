using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_019_JA_03 : CardInfo
{
    public CardInfo_019_JA_03()
    {
        this.cardNo = "019_JA_03";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "ポンゴ";
        this.cardName2 = "決意の父犬";
        this.power = 3;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.GraceTran;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.OneHundredAndOneDalmatians;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【たそがれの遠吠え】各ターンに一度、２(インク) ： あなたのデッキの一番上のカードを公開する。それがキャラクター・カードなら、手札に加える。そうでないなら、デッキの一番下に置く。";
    }
}
