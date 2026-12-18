using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_215_JA_01 : CardInfo
{
    public CardInfo_215_JA_01()
    {
        this.cardNo = "215_JA_01";
        this.inkCost = 7;
        this.availableInk = true;
        this.cardName1 = "シンバ";
        this.cardName2 = "帰還した王";
        this.power = 4;
        this.toughness = 6;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.NicholasKole;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.King };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Challenger4 };
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "果敢+４（このキャラクターはチャレンジしている間、+４(攻撃力)される。）\r\n 【飛び掛かり】あなたのターンの間、このキャラクターは回避を得る。（このキャラクターは回避を持つキャラクターにチャレンジできる。）";
    }
}
