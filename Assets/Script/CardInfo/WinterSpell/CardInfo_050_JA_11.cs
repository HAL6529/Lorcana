using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_050_JA_11 : CardInfo
{
    public CardInfo_050_JA_11()
    {
        this.cardNo = "050_JA_11";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "アナ";
        this.cardName2 = "なごみの女王";
        this.power = 5;
        this.toughness = 5;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AubreyArcher;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Queen };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.Frozen;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "【非凡なる変成】このターンにカードがいずれかのプレイヤーの捨て札を離れていたなら、このカードは変身０(インク)を得る。（０(インク)を支払うことであなたの《アナ》の上にこのカードをプレイしてもよい。）\r\n 【心のぬくもり】このキャラクターがクエストするたび、あなたの捨て札にあるキャラクター・カード１枚の(ロア値)と同じ数のロアを得てもよい。そうしたなら、それをデッキの一番下に置く。";
    }
}
