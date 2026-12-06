using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_065_JA_04 : CardInfo
{
    public CardInfo_065_JA_04()
    {
        this.cardNo = "065_JA_04";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "薔薇のランタン";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.GabrielAngelo;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.BeautyAndTheBeast;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【神秘の花弁】(エグザード)，２(インク)： キャラクター１体を選び、そのキャラクターからダメージ・カウンター１つを、選んだ対戦相手のキャラクター１体に移動する。";
    }
}
