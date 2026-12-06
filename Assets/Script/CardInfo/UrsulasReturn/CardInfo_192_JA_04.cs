using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_192_JA_04 : CardInfo
{
    public CardInfo_192_JA_04()
    {
        this.cardNo = "192_JA_04";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ラジャー";
        this.cardName2 = "王室の守護者";
        this.power = 3;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.SandaraTang;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【虎視爛々】あなたの手札が０枚である間、コスト４以下のキャラクターはこのキャラクターにチャレンジできない。";
    }
}
