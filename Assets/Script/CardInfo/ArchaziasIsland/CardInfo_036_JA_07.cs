using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_036_JA_07 : CardInfo
{
    public CardInfo_036_JA_07()
    {
        this.cardNo = "036_JA_07";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "カルホーン";
        this.cardName2 = "歴戦の猛者";
        this.power = 2;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AlicePisoni;
        this.classList = new List<EnumController.Class>() { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Racer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.WreckItRalph;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【戦術的優位】このキャラクターをプレイしたとき、カードを１枚選んで捨てることで対戦相手のキャラクター１体を選び、あなたの次のターンの始めまで、-３(攻撃力)してもよい。";
    }
}
