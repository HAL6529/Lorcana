using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_199_JA_13 : CardInfo
{
    public CardInfo_199_JA_13()
    {
        this.cardNo = "199_JA_13";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "勇気を出して！";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.EmilyAbeydeera;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Common;
        this.cardText = "（コスト２以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n あなたのすべてのキャラクターとロケーションはあなたの次のターンの始めまで、耐久 +１を得る。（耐久 +１を持つキャラクターとロケーションに与えられるダメージは１減る。）";
    }
}
