using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_212_JA_07 : CardInfo
{
    public CardInfo_212_JA_07()
    {
        this.cardNo = "212_JA_07";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "トランプ";
        this.cardName2 = "切れ者の犬";
        this.power = 1;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.BrieSchmida;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.LadyAndTheTramp;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【どうした、お嬢ちゃん？】あなたの場に《レディ》という名前のキャラクターがいるなら、このキャラクターをプレイするコストの支払いは１(インク)減る。\r\n 【冗談言ってる時じゃないぞ】このキャラクターをプレイしたとき、あなたのキャラクター１体を選び、このターン、あなたの場の他のキャラクターと同じ数だけ +１(インク)する。";
    }
}
