using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_153_JA_07 : CardInfo
{
    public CardInfo_153_JA_07()
    {
        this.cardNo = "153_JA_07";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "クララベル";
        this.cardName2 = "報道特派員";
        this.power = 3;
        this.toughness = 3;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.StefanoSpagnuolo;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Support };
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "支援（このキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、これの(攻撃力)をそれの(攻撃力)に加えてもよい。）\r\n 【ここで最新ニュースです】支援を持つあなたの他のキャラクターは+１(攻撃力)される。";
    }
}
