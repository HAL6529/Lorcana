using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_177_JA_01 : CardInfo
{
    public CardInfo_177_JA_01()
    {
        this.cardNo = "177_JA_01";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ドナルドダック";
        this.cardName2 = "銃士";
        this.power = 2;
        this.toughness = 5;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.DavAugereau;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Musketeer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Bodyguard };
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "護衛（このキャラクターをエグザートで場に出してもよい。あなたのキャラクターにチャレンジする対戦相手のキャラクターは、可能なら護衛を持つキャラクターを選ぶ。）\r\n 【油断するなよ！】あなたのターンの間、あなたの銃士・キャラクターは回避を得る。（回避を持つキャラクターは回避を持つキャラクターにチャレンジできる。）";
    }
}
