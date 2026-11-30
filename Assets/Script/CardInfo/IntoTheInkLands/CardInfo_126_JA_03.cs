using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_126_JA_03 : CardInfo
{
    public CardInfo_126_JA_03()
    {
        this.cardNo = "126_JA_03";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "早撃ち";
        this.cardName2 = "的外れな狙撃手";
        this.power = 3;
        this.toughness = 1;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.DennyMinonne;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.RobinHood;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【バッチリこん】あなたの《とんま》という名前のキャラクターは+１(ロア値)される。";
    }
}
