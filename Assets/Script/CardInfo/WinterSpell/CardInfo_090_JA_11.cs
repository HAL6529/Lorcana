using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_090_JA_11 : CardInfo
{
    public CardInfo_090_JA_11()
    {
        this.cardNo = "090_JA_11";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "トッド";
        this.cardName2 = "やんちゃな子ぎつね";
        this.power = 2;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.MaliaEwart;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.TheFoxAndTheHound;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【ねえ、これ見てよ！】このキャラクターがクエストするたび、以下から１つを選ぶ。\r\n • ロアを１つ得る。\r\n • あなたのキャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、回避を得る。（回避を持つキャラクターには回避を持つキャラクターのみがチャレンジできる。）";
    }
}
