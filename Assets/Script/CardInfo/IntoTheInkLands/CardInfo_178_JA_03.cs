using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_178_JA_03 : CardInfo
{
    public CardInfo_178_JA_03()
    {
        this.cardNo = "178_JA_03";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "リトル・ジョン";
        this.cardName2 = "とんちに長けた無法者";
        this.power = 4;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.FilipeLaurentino;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Shift4 };
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.RobinHood;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "変身４（４(インク)を支払うことであなたの《リトル・ジョン》の上にこのカードをプレイしてもよい。）\r\n 【いいか？大旦那】このキャラクターがエグザートしている間、護衛を持つあなたのキャラクターは耐久 +１を得て、+１(ロア値)される。（耐久 +１を持つキャラクターに与えられるダメージは１減る。）";
    }
}
