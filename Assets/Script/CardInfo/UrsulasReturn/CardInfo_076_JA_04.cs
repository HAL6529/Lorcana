using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_076_JA_04 : CardInfo
{
    public CardInfo_076_JA_04()
    {
        this.cardNo = "076_JA_04";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "ヘラ";
        this.cardName2 = "神々の女王";
        this.power = 1;
        this.toughness = 3;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.RaquelVillanueva;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Queen, EnumController.Class.Deity };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Ward };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Hercules;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "魔除（対戦相手はチャレンジ以外でこのキャラクターを選べない。）\r\n 【守りの女神】あなたの《ゼウス》という名前のキャラクターは魔除を得る。\r\n 【あなたは真のヒーローよ】あなたの《ヘラクレス》という名前のキャラクターは回避を得る。（回避を持つキャラクターには回避を持つキャラクターだけがチャレンジできる。）";
    }
}
