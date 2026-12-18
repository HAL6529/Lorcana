using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_117_JA_01 : CardInfo
{
    public CardInfo_117_JA_01()
    {
        this.cardNo = "117_JA_01";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "モアナ";
        this.cardName2 = "海に選ばれし者";
        this.power = 2;
        this.toughness = 6;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.TanishaCherislin;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【本当のあなたになって】このキャラクターをプレイしたとき、《テ・カァ》という名前のキャラクター１体を選び、退場させてもよい。";
    }
}
