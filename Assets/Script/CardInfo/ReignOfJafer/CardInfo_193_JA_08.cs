using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_193_JA_08 : CardInfo
{
    public CardInfo_193_JA_08()
    {
        this.cardNo = "193_JA_08";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ÉJÅ[Éì";
        this.cardName2 = "åRîn";
        this.power = 2;
        this.toughness = 7;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.DefneTozum;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.TheJungleBook;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "";
    }
}
