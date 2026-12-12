using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_002_JA_12 : CardInfo
{
    public CardInfo_002_JA_12()
    {
        this.cardNo = "002_JA_12";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "モンタリー・ジャック";
        this.cardName2 = "目を光らせるレンジャー";
        this.power = 1;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MariaDresden;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Chipmunk;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【鳥の視点】このキャラクターをプレイしたとき、あなたのデッキの一番上のカードを公開してもよい。それがキャラクター・カードなら、手札に加えてもよい。公開したカードが手札に加えられていないなら、デッキの一番下に置く。";
    }
}
