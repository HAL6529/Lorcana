using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_071_JA_13 : CardInfo
{
    public CardInfo_071_JA_13()
    {
        this.cardNo = "071_JA_13";
        this.inkCost = 1;
        this.availableInk = true;
        this.cardName1 = "魔法のはちみつの杖";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.KaitlinCuthbertson;
        this.classList = new List<EnumController.Class> { EnumController.Class.Hunny };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.WinnieThePooh;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【はちの巣からのおくりもの】あなたの各ターンに一度、１(インク)を支払うことであなたのキャラクター１体を選び、そのキャラクターにあなたの次のターンの始めまで、ハニー・クラスを得させてもよい。\r\n 【すばやさの魔法】(エグザード)，２(インク)：あなたのハニー・キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、回避を得る。（回避を持つキャラクターには回避を持つキャラクターのみがチャレンジできる。）";
    }
}
