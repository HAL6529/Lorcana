using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_097_JA_11 : CardInfo
{
    public CardInfo_097_JA_11()
    {
        this.cardNo = "097_JA_11";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "あの世行き！知恵がないとね";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.EvaWidermann;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.TheFoxAndTheHound;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "（コスト４以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n 以下から１つを選ぶ。\r\n • カードを１枚引く。あなたのキャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、+１(ロア値)され、回避を得る。（回避を持つキャラクターには回避を持つキャラクターのみがチャレンジできる。）\r\n • ダメージを受けているキャラクター１体を選び、退場させる。";
    }
}
