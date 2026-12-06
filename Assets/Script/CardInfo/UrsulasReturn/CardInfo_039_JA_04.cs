using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_039_JA_04 : CardInfo
{
    public CardInfo_039_JA_04()
    {
        this.cardNo = "039_JA_04";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ブルーノ・マドリガル";
        this.cardName2 = "おじ気づいたおじさん";
        this.power = 3;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JuanDiegoLeon;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Ally, EnumController.Class.Madrigal };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Evasive };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Encanto;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "回避（このキャラクターには回避を持つキャラクターだけがチャレンジできる。）\r\n 【その目で見るといい】(エグザード)： カードの名前１つを指定し、その後あなたのデッキの一番上のカードを公開する。それが指定した名前のカードなら、手札に加え、ロアを３つ得る。そうでないなら、デッキの一番上に置く。";
    }
}
