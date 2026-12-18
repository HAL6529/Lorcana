using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_023_JA_06 : CardInfo
{
    public CardInfo_023_JA_06()
    {
        this.cardNo = "023_JA_06";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ルー";
        this.cardName2 = "いちばんちいさな海賊";
        this.power = 1;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.GianlucaBarone;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Ally, EnumController.Class.Pirate };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.WinnieThePooh;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【ぼくも海賊だよ！】このキャラクターをプレイしたとき、キャラクター１体を選び、あなたの次のターンの始めまで、-２(攻撃力)してもよい。";
    }
}
