using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_188_JA_02 : CardInfo
{
    public CardInfo_188_JA_02()
    {
        this.cardNo = "188_JA_02";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "魔法のほうき";
        this.cardName2 = "産業用モデル";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.CristianRomero;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Broom };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.Fantasia;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【ピッカピカに】このキャラクターをプレイしたとき、キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、耐久+１を得る。（耐久+１を持つキャラクターに与えられるダメージは１減る。）";
    }
}
