using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_085_JA_05 : CardInfo
{
    public CardInfo_085_JA_05()
    {
        this.cardNo = "085_JA_05";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "アナ";
        this.cardName2 = "外交的な女王";
        this.power = 2;
        this.toughness = 3;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.DylanBonnerAndCelesteJamneck;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Queen };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Frozen;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "【女王の決議】このキャラクターをプレイしたとき、２(インク)を支払うことで以下から１つを選んでもよい。\r\n ・各対戦相手はカードを１枚選んで捨てる。\r\n ・キャラクター１体を選び、このターン、+２(攻撃力)する。\r\n ・ダメージを受けているキャラクター１体を選び、退場させる。";
    }
}
