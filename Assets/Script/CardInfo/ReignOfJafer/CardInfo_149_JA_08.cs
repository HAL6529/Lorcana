using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_149_JA_08 : CardInfo
{
    public CardInfo_149_JA_08()
    {
        this.cardNo = "149_JA_08";
        this.inkCost = 1;
        this.availableInk = false;
        this.cardName1 = "導火線点火";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.KennethAnderson;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby, EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "キャラクター１体を選び、あなたの場のエグザートしているキャラクターと同じ数のダメージを与える。";
    }
}
