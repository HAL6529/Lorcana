using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_072_JA_13 : CardInfo
{
    public CardInfo_072_JA_13()
    {
        this.cardNo = "072_JA_13";
        this.inkCost = 4;
        this.availableInk = false;
        this.cardName1 = "ヴァインズの源泉";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AndrewTheophilopoulos;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【抽出】対戦相手のキャラクター１体がクエストするたび、そのキャラクターのプレイヤーが１(インク)を支払わないかぎり、あなたはロアを１つ得る。\r\n 【怪花の輝き】(エグザード)，２(インク)：ロアを１つ得る。";
    }
}
