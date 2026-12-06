using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_022_JA_04 : CardInfo
{
    public CardInfo_022_JA_04()
    {
        this.cardNo = "022_JA_04";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "エリック王子";
        this.cardName2 = "アースラの花婿";
        this.power = 5;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.AishaDurmagambetova;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Prince };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift4 };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.TheLittleMermaid;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "変身４（４(インク)を支払うことであなたの《エリック王子》の上にこのカードをプレイしてもよい。）\r\n 【ヴァネッサの呪縛】あなたの場に《アースラ》という名前のキャラクターがいる間、このキャラクターは護衛を得て、+２(意志力)される。（あなたのキャラクターにチャレンジする対戦相手のキャラクターは、可能なら護衛を持つキャラクターを選ぶ。）";
    }
}
