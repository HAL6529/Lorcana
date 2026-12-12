using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_187_JA_11 : CardInfo
{
    public CardInfo_187_JA_11()
    {
        this.cardNo = "187_JA_11";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "アンジェラ";
        this.cardName2 = "夜の戦士";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JennaGray;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Ally, EnumController.Class.Gargoyle };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.Gargoyles;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【影の力】このキャラクターをプレイしたとき、キャラクター１体を選び、そのキャラクターにあなたの次のターンの始めまで、果敢+２と耐久+２を得させてもよい。（果敢+２を持つキャラクターはチャレンジしている間、+２(攻撃力)される。耐久+２を持つキャラクターに与えられるダメージは２減る。）\r\n 【永遠の夜】あなたのガーゴイル・キャラクターは“昼は石像”という能力を失う。";
    }
}
