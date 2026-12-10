using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_221_JA_07 : CardInfo
{
    public CardInfo_221_JA_07()
    {
        this.cardNo = "221_JA_07";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "ミッキーマウス";
        this.cardName2 = "勇気の戦士";
        this.power = 1;
        this.toughness = 1;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MariaZafrilla;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【ボクに続け！】あなたのターンの間、このキャラクターがチャレンジ中に他のキャラクター１体を退場させるたび、キャラクター１枚をコストを支払わずにプレイしてもよい。";
    }
}
